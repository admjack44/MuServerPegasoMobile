using System.Collections.Generic;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Configuración de mapa/mundo compatible con Mu Monarch.
    /// </summary>
    public class MapData
    {
        public int MapId { get; set; }
        public string MapName { get; set; } = "";
        public int Width { get; set; }
        public int Height { get; set; }
        public byte TileSize { get; set; } = 32; // Píxeles por tile
        
        // Propiedades del mapa
        public bool IsPvP { get; set; }
        public bool IsPartyZone { get; set; }
        public bool IsGuildZone { get; set; }
        public bool IsDungeon { get; set; }      // Es mazmorra instanciada
        public int RecommendedLevel { get; set; }
        public int RecommendedCombatPower { get; set; }
        
        // Conexiones y spawns
        public List<MapPortal> Portals { get; set; } = new();
        public List<MapSpawn> MonsterSpawns { get; set; } = new();
        public List<MapNpc> NPCs { get; set; } = new();
    }

    /// <summary>
    /// Portal que conecta entre mapas.
    /// </summary>
    public class MapPortal
    {
        public int PortalId { get; set; }
        public string PortalName { get; set; } = "";
        public short PosX { get; set; }
        public short PosY { get; set; }
        public int DestinationMapId { get; set; }
        public short DestinationX { get; set; }
        public short DestinationY { get; set; }
        public int RequiredLevel { get; set; }
    }

    /// <summary>
    /// Punto de spawn de monstruos.
    /// </summary>
    public class MapSpawn
    {
        public int SpawnId { get; set; }
        public int MonsterGroupId { get; set; }
        public short PosX { get; set; }
        public short PosY { get; set; }
        public int Quantity { get; set; }
        public int RespawnIntervalSeconds { get; set; }
        public int MinLevel { get; set; }       // Nivel mínimo de spawns
        public int MaxLevel { get; set; }       // Nivel máximo de spawns
    }

    /// <summary>
    /// NPC en el mapa.
    /// </summary>
    public class MapNpc
    {
        public int NpcId { get; set; }
        public string NpcName { get; set; } = "";
        public short PosX { get; set; }
        public short PosY { get; set; }
        public string NpcType { get; set; } = ""; // Merchant, Guard, Quest, etc.
        public int DialogId { get; set; }
    }
}