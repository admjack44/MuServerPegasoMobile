using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MuPegaso.Shared.Services
{
    /// <summary>
    /// Manejador de comunicación cross-server para eventos PvP.
    /// Gestiona envío, recepción y sincronización de mensajes.
    /// </summary>
    public class CrossServerCommunicationHandler
    {
        private readonly Dictionary<int, List<CrossServerMessage>> _messageQueues;
        private readonly Dictionary<int, DateTime> _serverLastHeartbeat;
        private int _nextMessageId = 1;

        public CrossServerCommunicationHandler()
        {
            _messageQueues = new Dictionary<int, List<CrossServerMessage>>();
            _serverLastHeartbeat = new Dictionary<int, DateTime>();
        }

        /// <summary>
        /// Envía un mensaje a otro servidor.
        /// </summary>
        public async Task<bool> SendMessageAsync(CrossServerMessage message)
        {
            try
            {
                if (message == null)
                    return false;

                message.MessageId = _nextMessageId++;
                message.Timestamp = DateTime.UtcNow;

                // Obtener o crear cola para el servidor destino
                if (!_messageQueues.ContainsKey(message.DestinationServerId))
                    _messageQueues[message.DestinationServerId] = new List<CrossServerMessage>();

                _messageQueues[message.DestinationServerId].Add(message);

                // Simular envío async
                await Task.Delay(10);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene los mensajes pendientes para un servidor.
        /// </summary>
        public List<CrossServerMessage> GetPendingMessages(int serverId, bool removeAfterGet = true)
        {
            if (!_messageQueues.ContainsKey(serverId))
                return new List<CrossServerMessage>();

            var messages = new List<CrossServerMessage>(_messageQueues[serverId]);

            if (removeAfterGet)
                _messageQueues[serverId].Clear();

            return messages;
        }

        /// <summary>
        /// Marca un mensaje como entregado.
        /// </summary>
        public bool AcknowledgeMessage(int messageId)
        {
            foreach (var queue in _messageQueues.Values)
            {
                var message = queue.FirstOrDefault(m => m.MessageId == messageId);
                if (message != null)
                {
                    message.IsAcknowledged = true;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Registra un heartbeat de servidor (para monitoreo).
        /// </summary>
        public void RegisterServerHeartbeat(int serverId)
        {
            _serverLastHeartbeat[serverId] = DateTime.UtcNow;
        }

        /// <summary>
        /// Obtiene si un servidor está activo.
        /// </summary>
        public bool IsServerActive(int serverId, int timeoutSeconds = 30)
        {
            if (!_serverLastHeartbeat.ContainsKey(serverId))
                return false;

            var timeSinceLastHeartbeat = DateTime.UtcNow - _serverLastHeartbeat[serverId];
            return timeSinceLastHeartbeat.TotalSeconds < timeoutSeconds;
        }

        /// <summary>
        /// Obtiene todos los servidores activos.
        /// </summary>
        public List<int> GetActiveServers(int timeoutSeconds = 30)
        {
            return _serverLastHeartbeat
                .Where(kvp => IsServerActive(kvp.Key, timeoutSeconds))
                .Select(kvp => kvp.Key)
                .ToList();
        }

        /// <summary>
        /// Reintenta enviar mensajes no entregados.
        /// </summary>
        public async Task RetryUnacknowledgedMessagesAsync()
        {
            foreach (var queue in _messageQueues.Values)
            {
                var unacked = queue.Where(m => !m.IsAcknowledged && m.RetryCount < 3).ToList();

                foreach (var message in unacked)
                {
                    message.RetryCount++;
                    // Reintentar envío (en implementación real, usar TCP/UDP)
                    await Task.Delay(100);
                }
            }
        }

        /// <summary>
        /// Limpia mensajes antiguos no entregados.
        /// </summary>
        public int CleanupOldMessages(int maxAgeMinutes = 10)
        {
            int cleaned = 0;
            var cutoffTime = DateTime.UtcNow.AddMinutes(-maxAgeMinutes);

            foreach (var queue in _messageQueues.Values)
            {
                var oldMessages = queue.Where(m => m.Timestamp < cutoffTime && m.IsAcknowledged).ToList();
                foreach (var message in oldMessages)
                {
                    queue.Remove(message);
                    cleaned++;
                }
            }

            return cleaned;
        }

        /// <summary>
        /// Obtiene estadísticas de comunicación.
        /// </summary>
        public CommunicationStats GetStats()
        {
            int totalMessages = _messageQueues.Values.Sum(q => q.Count);
            int pendingMessages = _messageQueues.Values.Sum(q => q.Count(m => !m.IsAcknowledged));

            return new CommunicationStats
            {
                TotalMessages = totalMessages,
                PendingMessages = pendingMessages,
                ActiveServers = GetActiveServers().Count,
                LastCleanup = DateTime.UtcNow
            };
        }
    }

    /// <summary>
    /// Estadísticas de comunicación cross-server.
    /// </summary>
    public class CommunicationStats
    {
        public int TotalMessages { get; set; }
        public int PendingMessages { get; set; }
        public int ActiveServers { get; set; }
        public DateTime LastCleanup { get; set; }
    }
}