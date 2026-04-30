using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using System.Collections.Concurrent;
using MuPegaso.GameServer.Combat;
using MuPegaso.GameServer.Drop;
using MuPegaso.GameServer.Persistence;
using MuPegaso.Shared.Network;
using MuPegaso.GameServer.World;
using MuPegaso.Shared;
using MuPegaso.Shared.Config;
using MuPegaso.Shared.Services;

namespace MuPegaso.GameServer.Network
{
    public class PacketProcessor
    {
        private readonly EntityManager _entities;
        private readonly CombatService _combatService;
        private readonly DropManager _dropManager;
        private readonly SkillSlotStore _skillSlotStore;
        private readonly ItemTableService _itemTableService;
        private readonly SkillTableService _skillTableService;
        private static int _nextWorldObjectId = 100000;
        private static readonly ConcurrentDictionary<int, WorldDropObject> _worldDrops = new();

        private sealed class WorldDropObject
        {
            public int ObjectId { get; set; }
            public int ItemCode { get; set; }
            public int MapId { get; set; }
            public short PosX { get; set; }
            public short PosY { get; set; }
        }

        public PacketProcessor(
            EntityManager entities,
            CombatService combatService,
            DropManager dropManager,
            SkillSlotStore skillSlotStore,
            ItemTableService itemTableService,
            SkillTableService skillTableService)
        {
            _entities = entities;
            _combatService = combatService;
            _dropManager = dropManager;
            _skillSlotStore = skillSlotStore;
            _itemTableService = itemTableService;
            _skillTableService = skillTableService;
        }

        public async Task Process(ClientSession session, OpCode code, BinaryReader reader)
        {
            switch (code)
            {
                case OpCode.C_CharacterSelect:
                    string charName = reader.ReadString();
                    Console.WriteLine($"[LOGIC] Solicitando datos de: {charName} al DataServer...");

                    // 1. Pedir datos al DataServer (MySQL)
                    var characterData = await FetchCharacterFromDataServer(charName);

                    if (characterData != null)
                    {
                        // 2. Crear instancia de Player con datos reales de la DB
                        var player = new Player
                        {
                            Character = new Character(characterData),
                            HP = 100, // Podrías cargar esto de la DB también
                            MaxHP = 100,
                            Session = session
                        };

                        int id = _entities.AddPlayer(player);
                        session.PlayerId = id;
                        session.AccountName = string.IsNullOrWhiteSpace(characterData.Name) ? "ADMJack" : characterData.Name;

                        // 3. Responder a Unity con el ID de Mundo y Stats
                        await session.Send(PacketFactory.Create(OpCode.S_CharacterData, bw => {
                            bw.Write(id);
                            bw.Write(player.X);
                            bw.Write(player.Y);
                            bw.Write(player.HP);
                            bw.Write(player.MaxHP);
                        }));
                        await SendStatsUpdateAsync(session, player);
                        await SendSkillSlotsAsync(session);

                        Console.WriteLine($"[WORLD] {charName} ha entrado al mapa (ID:{id})");
                    }
                    break;

                case OpCode.C_Move:
                    if (_entities.Players.TryGetValue(session.PlayerId, out var p))
                    {
                        p.X = reader.ReadInt16();
                        p.Y = reader.ReadInt16();
                        // Example of dirty persistence: movement reward updates EXP asynchronously.
                        p.AddExperience(1);
                        await SendStatsUpdateAsync(session, p);
                        // Aquí iría el Broadcast a otros jugadores cercanos
                    }
                    break;

                case OpCode.C_Attack:
                    if (!_entities.Players.TryGetValue(session.PlayerId, out var attacker))
                        break;

                    if (reader.BaseStream.Length - reader.BaseStream.Position < 4)
                        break;

                    int targetId = reader.ReadInt32();
                    if (!_entities.Players.TryGetValue(targetId, out var target))
                        break;

                    var result = _combatService.TryProcessAttack(
                        attacker,
                        target,
                        DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());

                    if (!result.Accepted)
                    {
                        Console.WriteLine($"[ANTI-HACK] Ataque rechazado {attacker.Name}->{target.Name}: {result.RejectReason}");
                        break;
                    }

                    byte flags = 0;
                    if (result.IsCritical) flags |= 1 << 0;
                    if (result.IsExcellent) flags |= 1 << 1;
                    if (result.IsDoubleDamage) flags |= 1 << 2;

                    var responsePacket = PacketFactory.Create(OpCode.S_AttackResult, bw =>
                    {
                        bw.Write(result.Hit);
                        bw.Write(attacker.SessionId);
                        bw.Write(target.SessionId);
                        bw.Write(result.Damage);
                        bw.Write(target.HP);
                        bw.Write(flags);
                    });

                    if (attacker.Session != null)
                        await attacker.Session.Send(responsePacket);
                    if (target.Session != null && target.Session != attacker.Session)
                        await target.Session.Send(responsePacket);

                    await SendStatsUpdateAsync(session, attacker);

                    if (result.Hit && target.HP <= 0 && target.IsMonster)
                    {
                        var drops = _dropManager.ResolveDrops(target.MonsterId, target.Character.Data.MapId);
                        if (drops.Count > 0)
                        {
                            Console.WriteLine($"[DROP] Monster {target.MonsterId} -> {drops.Count} items para {attacker.Name}");
                            foreach (var drop in drops)
                            {
                                Console.WriteLine($"[DROP] Item:{drop.ItemId} Lv:{drop.ItemLevel} Luck:{drop.Luck} Life:{drop.LifeOptionLevel} ExcMask:{drop.ExcellentOptionsMask}");
                                await BroadcastObjectSpawnAsync(
                                    target.Character.Data.MapId,
                                    target.X,
                                    target.Y,
                                    drop.ItemId);
                            }
                        }
                    }
                    break;

                case OpCode.C_SkillSlotsSave:
                    {
                        string accountName = reader.ReadString();
                        int count = Math.Clamp(reader.ReadInt32(), 0, 16);
                        var slots = new int[count];
                        for (int i = 0; i < count; i++)
                            slots[i] = reader.ReadInt32();

                        var resolvedAccount = string.IsNullOrWhiteSpace(accountName) ? session.AccountName : accountName;
                        await _skillSlotStore.SaveSlotsAsync(resolvedAccount, slots);
                        await SendSkillSlotsAsync(session, resolvedAccount);
                    }
                    break;

                case OpCode.C_SaveSkillKeybind:
                    {
                        string accountName = reader.ReadString();
                        int slotIndex = Math.Clamp(reader.ReadInt32(), 0, 15);
                        int skillId = reader.ReadInt32();

                        var resolvedAccount = string.IsNullOrWhiteSpace(accountName) ? session.AccountName : accountName;
                        await _skillSlotStore.SaveSlotAsync(resolvedAccount, slotIndex, skillId);
                        await SendSkillSlotsAsync(session, resolvedAccount);
                    }
                    break;

                case OpCode.C_PickObject:
                    {
                        if (!_entities.Players.TryGetValue(session.PlayerId, out var picker))
                            break;
                        if (reader.BaseStream.Length - reader.BaseStream.Position < 4)
                            break;

                        int objectId = reader.ReadInt32();
                        await HandlePickObjectAsync(picker, objectId);
                    }
                    break;

                case OpCode.C_EquipItem:
                    {
                        int characterId = reader.ReadInt32();
                        int inventorySlot = reader.ReadInt32();
                        int equipmentSlot = reader.ReadInt32();
                        int? requestId = (reader.BaseStream.Length - reader.BaseStream.Position) >= 4
                            ? reader.ReadInt32()
                            : null;

                        await HandleEquipItemAsync(session, characterId, inventorySlot, equipmentSlot, requestId);
                    }
                    break;
            }
        }

        private async Task HandleEquipItemAsync(ClientSession session, int characterId, int inventorySlot, int equipmentSlot, int? requestId)
        {
            if (!_entities.Players.TryGetValue(session.PlayerId, out var player) || player.Character?.Data == null)
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.InvalidSession, "Invalid session.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            if (characterId != session.PlayerId)
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.CharacterMismatch, "Character mismatch.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            if (inventorySlot < 0 || inventorySlot >= ItemConstants.MaxInventorySlots)
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.InvalidInventorySlot, "Invalid inventory slot.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            var inventory = ParseInventory(player.Character.Data.Inventory);
            EnsureInventorySize(inventory, ItemConstants.MaxInventorySlots);
            int itemId = inventory[inventorySlot];
            if (itemId <= 0)
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.ItemNotFound, "No item in source slot.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            if (!_itemTableService.TryGetById(itemId, out var itemEntry))
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.ItemNotFound, "Item does not exist in table.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            if (!IsEquipmentSlotAllowed(equipmentSlot, itemEntry))
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.InvalidEquipmentSlot, "Item cannot be equipped in this slot.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            if (!itemEntry.SupportsClass(player.Character.Data.Class))
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.ItemNotAllowedForClass, "Class is not allowed for this item.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            if (!_itemTableService.CanCharacterUse(
                    itemId,
                    player.Character.Data.Class,
                    player.Character.Data.Level,
                    player.Character.Data.Str,
                    player.Character.Data.Agi,
                    player.Character.Data.Ene,
                    player.Character.Data.Vit,
                    player.Character.Data.Cmd))
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.RequirementsNotMet, "Requirements not met.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            int currentEquipped = player.EquippedItems.TryGetValue(equipmentSlot, out var equippedValue) ? equippedValue : 0;
            if (currentEquipped == itemId)
            {
                await SendEquipResultAsync(session, false, EquipErrorCodes.DuplicateEquip, "Item already equipped in target slot.", 0, requestId, Array.Empty<(byte, int, int)>(), Array.Empty<(string, long)>());
                return;
            }

            inventory[inventorySlot] = currentEquipped;
            player.EquippedItems[equipmentSlot] = itemId;
            player.SetInventory(SerializeInventory(inventory));

            int appliedSkillId = 0;
            if (itemEntry.IsWeaponLike())
            {
                int candidateSkill = itemEntry.SkillIndex;
                if (candidateSkill > 0 && _skillTableService.Exists(candidateSkill))
                {
                    player.EquippedWeaponSkillIndex = candidateSkill;
                    appliedSkillId = candidateSkill;
                }
            }

            int previousCp = player.Character.Data.CombatPower;
            player.Character.Data.CombatPower = CalculateCombatPower(player);

            var inventoryDelta = new List<(byte, int, int)>
            {
                (0, inventorySlot, inventory[inventorySlot]),
                (1, equipmentSlot, itemId)
            };

            var statsDelta = new List<(string, long)>();
            if (previousCp != player.Character.Data.CombatPower)
                statsDelta.Add(("CombatPower", player.Character.Data.CombatPower));
            if (appliedSkillId > 0)
                statsDelta.Add(("WeaponSkill", appliedSkillId));

            await SendEquipResultAsync(session, true, EquipErrorCodes.None, "OK", appliedSkillId, requestId, inventoryDelta, statsDelta);
            await SendStatsUpdateAsync(session, player);
        }

        private static bool IsEquipmentSlotAllowed(int equipmentSlot, ItemTableEntry entry)
        {
            if (equipmentSlot < 0 || equipmentSlot >= ItemConstants.MaxEquipSlots)
                return false;

            if (entry.Slot > 0)
                return entry.Slot == equipmentSlot;

            if (entry.IsWeaponLike())
                return equipmentSlot == 0 || equipmentSlot == 1;

            return true;
        }

        private static List<int> ParseInventory(string raw)
        {
            var list = new List<int>();
            if (string.IsNullOrWhiteSpace(raw))
                return list;

            string[] parts = raw.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                if (int.TryParse(part, out int value))
                    list.Add(value);
                else
                    list.Add(0);
            }
            return list;
        }

        private static void EnsureInventorySize(List<int> inventory, int size)
        {
            while (inventory.Count < size)
                inventory.Add(0);
        }

        private static string SerializeInventory(List<int> inventory)
        {
            return string.Join(",", inventory);
        }

        private static int CalculateCombatPower(Player player)
        {
            int basePower = player.Character.Data.Level + player.Character.Data.Str + player.Character.Data.Agi + player.Character.Data.Vit + player.Character.Data.Ene + player.Character.Data.Cmd;
            int equipBonus = player.EquippedItems.Count * 10;
            return Math.Max(0, basePower + equipBonus);
        }

        private static async Task SendEquipResultAsync(
            ClientSession session,
            bool success,
            int errorCode,
            string message,
            int appliedSkillId,
            int? requestId,
            IReadOnlyList<(byte Scope, int Slot, int ItemId)> inventoryDelta,
            IReadOnlyList<(string Stat, long Value)> statsDelta)
        {
            await session.Send(PacketFactory.Create(OpCode.S_EquipItemResult, bw =>
            {
                bw.Write(success);
                bw.Write(errorCode);
                bw.Write(message ?? string.Empty);
                bw.Write(appliedSkillId);
                bw.Write(requestId ?? 0);

                bw.Write(inventoryDelta.Count);
                for (int i = 0; i < inventoryDelta.Count; i++)
                {
                    bw.Write(inventoryDelta[i].Scope);
                    bw.Write(inventoryDelta[i].Slot);
                    bw.Write(inventoryDelta[i].ItemId);
                }

                bw.Write(statsDelta.Count);
                for (int i = 0; i < statsDelta.Count; i++)
                {
                    bw.Write(statsDelta[i].Stat);
                    bw.Write(statsDelta[i].Value);
                }
            }));
        }

        private async Task<CharacterData?> FetchCharacterFromDataServer(string name)
        {
            try
            {
                using var client = new TcpClient("127.0.0.1", 55960);
                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream) { AutoFlush = true };
                using var reader = new StreamReader(stream);

                await writer.WriteLineAsync($"GET|{name}");
                string? json = await reader.ReadLineAsync();

                if (!string.IsNullOrEmpty(json) && json != "null")
                {
                    return JsonSerializer.Deserialize<CharacterData>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Fallo al conectar con DataServer: {ex.Message}");
            }
            return null;
        }

        private static async Task SendStatsUpdateAsync(ClientSession session, Player player)
        {
            if (session == null || player == null)
                return;

            await session.Send(PacketFactory.Create(OpCode.S_UpdateStats, bw =>
            {
                bw.Write(player.HP);
                bw.Write(player.MaxHP);
                bw.Write(player.MP);
                bw.Write(player.MaxMP);
                bw.Write(player.Character.Data.Zen);
                bw.Write(player.Character.Data.Experience);
            }));
        }

        private async Task SendSkillSlotsAsync(ClientSession session, string? accountOverride = null)
        {
            string accountName = string.IsNullOrWhiteSpace(accountOverride) ? session.AccountName : accountOverride;
            var slots = await _skillSlotStore.GetSlotsAsync(accountName);
            await session.Send(PacketFactory.Create(OpCode.S_SkillSlotsUpdate, bw =>
            {
                bw.Write(accountName ?? "ADMJack");
                bw.Write(slots.Length);
                for (int i = 0; i < slots.Length; i++)
                    bw.Write(slots[i]);
            }));
        }

        private async Task BroadcastObjectSpawnAsync(int mapId, short posX, short posY, int itemCode)
        {
            int objectId = Interlocked.Increment(ref _nextWorldObjectId);
            _worldDrops[objectId] = new WorldDropObject
            {
                ObjectId = objectId,
                ItemCode = itemCode,
                MapId = mapId,
                PosX = posX,
                PosY = posY
            };

            byte[] packet = PacketFactory.Create(OpCode.S_ObjectSpawn, bw =>
            {
                bw.Write(objectId);
                bw.Write(itemCode);
                bw.Write((int)posX);
                bw.Write((int)posY);
            });

            foreach (var p in _entities.Players.Values)
            {
                if (p == null || p.Session == null || p.IsMonster)
                    continue;

                if (p.Character.Data.MapId != mapId)
                    continue;

                float dx = p.X - posX;
                float dy = p.Y - posY;
                float dist = MathF.Sqrt((dx * dx) + (dy * dy));
                if (dist > 25f)
                    continue;

                await p.Session.Send(packet);
            }
        }

        private async Task HandlePickObjectAsync(Player picker, int objectId)
        {
            if (picker == null || picker.Session == null)
                return;

            if (!_worldDrops.TryGetValue(objectId, out var drop))
                return;

            if (picker.Character.Data.MapId != drop.MapId)
                return;

            float dx = picker.X - drop.PosX;
            float dy = picker.Y - drop.PosY;
            float dist = MathF.Sqrt((dx * dx) + (dy * dy));
            if (dist > 4.5f)
                return;

            if (!_worldDrops.TryRemove(objectId, out _))
                return;

            AppendInventoryItem(picker, drop.ItemCode);
            await BroadcastObjectDespawnAsync(drop.MapId, drop.PosX, drop.PosY, objectId);
        }

        private static void AppendInventoryItem(Player player, int itemCode)
        {
            if (player == null)
                return;

            string current = player.Character.Data.Inventory ?? string.Empty;
            string appended = string.IsNullOrWhiteSpace(current)
                ? itemCode.ToString()
                : current + "," + itemCode;
            player.SetInventory(appended);
        }

        private async Task BroadcastObjectDespawnAsync(int mapId, short posX, short posY, int objectId)
        {
            byte[] packet = PacketFactory.Create(OpCode.S_ObjectDespawn, bw =>
            {
                bw.Write(objectId);
            });

            foreach (var p in _entities.Players.Values)
            {
                if (p == null || p.Session == null || p.IsMonster)
                    continue;

                if (p.Character.Data.MapId != mapId)
                    continue;

                float dx = p.X - posX;
                float dy = p.Y - posY;
                float dist = MathF.Sqrt((dx * dx) + (dy * dy));
                if (dist > 25f)
                    continue;

                await p.Session.Send(packet);
            }
        }
    }
}