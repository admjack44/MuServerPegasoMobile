using MuPegaso.GameServer.Network;
using MuPegaso.GameServer.Combat;
using MuPegaso.GameServer.Drop;
using MuPegaso.GameServer.Persistence;
using MuPegaso.GameServer.Engine;
using MuPegaso.GameServer.World;
using MuPegaso.Shared.Services;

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

var itemTableService = new ItemTableService();
string itemTablePath = ResolveItemTablePath();
itemTableService.LoadFromFile(itemTablePath);
Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ItemTable cargada: {itemTableService.Count} items ({itemTablePath})");

var skillTableService = new SkillTableService();
string? skillTablePath = ResolveSkillTablePath();
if (!string.IsNullOrWhiteSpace(skillTablePath))
{
    skillTableService.LoadFromFile(skillTablePath);
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] SkillTable cargada: {skillTableService.Count} skills ({skillTablePath})");
}

var entityManager = new EntityManager(saveQueue);
var combatService = new CombatService();
var serverEngine = new ServerEngine(55901, entityManager, combatService, dropManager, skillSlotStore, itemTableService, skillTableService);
var gameLoop = new GameLoop(entityManager);

// 2. Iniciar el Heartbeat (Latido del Servidor para Regeneración y Lógica)
gameLoop.Start();

// 3. Lanzar el Motor de Red
Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Servicios de Mundo iniciados.");
Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Servidor listo para recibir conexiones de Unity...");

await serverEngine.Run();

static string ResolveItemTablePath()
{
    // 1) override explícito por entorno
    string? env = Environment.GetEnvironmentVariable("MUPEGASO_ITEM_TABLE");
    if (!string.IsNullOrWhiteSpace(env) && File.Exists(env))
        return env;

    // 2) ruta junto al publish/build
    string localData = Path.Combine(AppContext.BaseDirectory, "Data", "item.txt");
    if (File.Exists(localData))
        return localData;

    // 3) fallback de workspace Unity (legacy flow)
    string workspaceFallback = @"E:\MuPegaso\Assets\_Project\item.txt";
    if (File.Exists(workspaceFallback))
        return workspaceFallback;

    throw new FileNotFoundException(
        "No se encontró item.txt. Define MUPEGASO_ITEM_TABLE o coloca Data/item.txt junto al GameServer.",
        localData);
}

static string? ResolveSkillTablePath()
{
    string? env = Environment.GetEnvironmentVariable("MUPEGASO_SKILL_TABLE");
    if (!string.IsNullOrWhiteSpace(env) && File.Exists(env))
        return env;

    string localData = Path.Combine(AppContext.BaseDirectory, "Data", "skill.txt");
    if (File.Exists(localData))
        return localData;

    string workspaceFallback = @"E:\MuPegaso\Assets\_Project\skill.txt";
    if (File.Exists(workspaceFallback))
        return workspaceFallback;

    return null;
}