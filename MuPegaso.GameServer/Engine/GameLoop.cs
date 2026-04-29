using System.Diagnostics;
using MuPegaso.GameServer.World;

namespace MuPegaso.GameServer.Engine
{
    public class GameLoop
    {
        private readonly EntityManager _entityManager;
        private bool _isRunning;
        private const int TickRate = 50; // 50ms = 20hz (Perfecto para Mu Mobile)

        public GameLoop(EntityManager entityManager)
        {
            _entityManager = entityManager;
        }

        public void Start()
        {
            _isRunning = true;
            Task.Run(Loop);
            Console.WriteLine("[ENGINE] GameLoop iniciado a 20Hz.");
        }

        private async Task Loop()
        {
            Stopwatch sw = new Stopwatch();

            while (_isRunning)
            {
                sw.Restart();

                // 1. Procesar lógica de mundo
                _entityManager.UpdateAll(TickRate);

                // 2. Aquí procesaríamos eventos globales (Eventos de invasión, etc.)

                sw.Stop();

                // Cálculo de tiempo de espera para mantener los 50ms constantes
                int delay = TickRate - (int)sw.ElapsedMilliseconds;
                if (delay > 0) await Task.Delay(delay);
            }
        }
    }
}