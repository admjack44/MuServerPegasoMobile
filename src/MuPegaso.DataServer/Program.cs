using System.Net;
using System.Net.Sockets;
using MuPegaso.DataServer;
using MuPegaso.DataServer.Network;

// Configuración Visual
Console.Title = "MU PEGASO - DATA SERVER [OFFICIAL CORE]";
Console.ForegroundColor = ConsoleColor.Green;

Console.WriteLine(@"
  __  __ _    _   _____  ______  _____           _____  ____  
 |  \/  | |  | | |  __ \|  ____|/ ____|   /\    / ____|/ __ \ 
 | \  / | |  | | | |__) | |__  | |  __   /  \  | (___ | |  | |
 | |\/| | |  | | |  ___/|  __| | | |_ | / /\ \  \___ \| |  | |
 | |  | | |__| | | |    | |____| |__| |/ ____ \ ____) | |__| |
 |_|  |_|\____/  |_|    |______|\_____/_/    \_\_____/ \____/ 
 [ DATA SERVER CORE - PORT: 55960 - DATABASE: MYSQL ]
");
Console.ResetColor();

// Configuración de conexión (Asegúrate de poner tu contraseña real aquí)
string connectionString = "Server=localhost;Database=mupegaso;User ID=root;Password=Jackxito68;";
var repository = new CharacterRepository(connectionString);

// Iniciar Listener
TcpListener listener = new TcpListener(IPAddress.Any, 55960);
listener.Start();

Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] DataServer Online. Esperando al GameServer...");

while (true)
{
    try
    {
        TcpClient gameServerClient = await listener.AcceptTcpClientAsync();
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Conexión establecida con el GameServer.");

        _ = Task.Run(async () => {
            try
            {
                using var stream = gameServerClient.GetStream();
                await PacketHandler.HandleRequest(stream, repository);
            }
            catch (Exception ex) { Console.WriteLine($"[ERROR] Sesión de datos interrumpida: {ex.Message}"); }
            finally { Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Transacción finalizada."); }
        });
    }
    catch (Exception ex) { Console.WriteLine($"[CRITICAL] Error en el Listener de Datos: {ex.Message}"); }
}