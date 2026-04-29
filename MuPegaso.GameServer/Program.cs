using MuPegaso.GameServer.Network;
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
var entityManager = new EntityManager();
var serverEngine = new ServerEngine(55901, entityManager);

// 2. Iniciar el Heartbeat (Latido del Servidor para Regeneración y Lógica)
_ = Task.Run(async () => {
    while (true)
    {
        try
        {
            // Procesamos 20 veces por segundo (50ms)
            foreach (var player in entityManager.Players.Values)
            {
                player.Update(50);
            }
        }
        catch (Exception ex) { /* Ignorar errores de concurrencia menores */ }

        await Task.Delay(50);
    }
});

// 3. Lanzar el Motor de Red
Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Servicios de Mundo iniciados.");
Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Servidor listo para recibir conexiones de Unity...");

await serverEngine.Run();