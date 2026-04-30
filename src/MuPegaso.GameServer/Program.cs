using MuPegaso.GameServer.Network;
using MuPegaso.GameServer.Combat;
using MuPegaso.GameServer.Drop;
using MuPegaso.GameServer.Persistence;
using MuPegaso.GameServer.Engine;
using MuPegaso.GameServer.World;

// Configuración Visual
Console.Title = "MU PEGASO - GAME SERVER [OFFICIAL CORE]";
Console.ForegroundColor = ConsoleColor.Cyan;

Console.WriteLine(@"
  __  __ _    _   _____  ______  _____           _____  ____  
 |  \/  | |  | | |  __ \|  ____|/ ____|   /\    / ____|/ __ \ 
 | \  / | |  | | | |__) | |__  | |  __   /  \  | (___ | |  | |
 | |\/| | |  | | |  ___/|  __| | | |_ | / /\ \  \___ \| |  | |
 | |  | | |__| | | |    | |____| |__| |/ ____ \ ____) | |__| |
 |_|  |_|\____/  |_|    |______|\_____/_/    \_\_____/ \____/ 
 [ GAME SERVER CORE - PORT: 55901 - TICKRATE: 20HZ ]
");
Console.ResetColor();

// 1. Inicialización de Componentes Core (Ultra Pro)
using var cts = new CancellationTokenSource();
var saveQueue = new CharacterSaveQueue("127.0.0.1", 55960);
_ = saveQueue.StartAsync(cts.Token);

var dropManager = new DropManager();
await dropManager.LoadAsync(Path.Combine(AppContext.BaseDirectory, "Config", "drops.json"), cts.Token);
var skillSlotStore = new SkillSlotStore(Path.Combine(AppContext.BaseDirectory, "Data", "skillslots.json"));
await skillSlotStore.InitializeAsync(cts.Token);

var entityManager = new EntityManager(saveQueue);
var combatService = new CombatService();
var serverEngine = new ServerEngine(55901, entityManager, combatService, dropManager, skillSlotStore);
var gameLoop = new GameLoop(entityManager);

// 2. Iniciar el Heartbeat (Latido del Servidor para Regeneración y Lógica)
gameLoop.Start();

// 3. Lanzar el Motor de Red
Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Servicios de Mundo iniciados.");
Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Servidor listo para recibir conexiones de Unity...");

await serverEngine.Run();