using System;
using System.IO;

namespace MuPegaso.Shared.Models
{
    /// <summary>
    /// Mensaje de comunicación entre servidores para eventos cross-server.
    /// Serializable para transmisión TCP/UDP.
    /// </summary>
    public class CrossServerMessage
    {
        public int MessageId { get; set; }
        public int SourceServerId { get; set; }
        public int DestinationServerId { get; set; }
        public CrossServerMessageType MessageType { get; set; }
        public DateTime Timestamp { get; set; }
        public byte[] Payload { get; set; } = Array.Empty<byte>();
        public bool IsAcknowledged { get; set; }
        public int RetryCount { get; set; }
        
        public CrossServerMessage() { }
        
        public CrossServerMessage(int sourceId, int destId, CrossServerMessageType type)
        {
            SourceServerId = sourceId;
            DestinationServerId = destId;
            MessageType = type;
            Timestamp = DateTime.UtcNow;
            Payload = Array.Empty<byte>();
        }
        
        /// <summary>
        /// Serializa el mensaje a bytes.
        /// </summary>
        public byte[] Serialize()
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);
            
            bw.Write(MessageId);
            bw.Write(SourceServerId);
            bw.Write(DestinationServerId);
            bw.Write((byte)MessageType);
            bw.Write(Timestamp.ToBinary());
            bw.Write(Payload.Length);
            if (Payload.Length > 0)
                bw.Write(Payload);
            bw.Write(IsAcknowledged);
            bw.Write(RetryCount);
            
            return ms.ToArray();
        }
        
        /// <summary>
        /// Deserializa el mensaje desde bytes.
        /// </summary>
        public static CrossServerMessage? Deserialize(byte[] data)
        {
            try
            {
                using var ms = new MemoryStream(data);
                using var br = new BinaryReader(ms);
                
                var msg = new CrossServerMessage
                {
                    MessageId = br.ReadInt32(),
                    SourceServerId = br.ReadInt32(),
                    DestinationServerId = br.ReadInt32(),
                    MessageType = (CrossServerMessageType)br.ReadByte(),
                    Timestamp = DateTime.FromBinary(br.ReadInt64()),
                };
                
                int payloadLength = br.ReadInt32();
                msg.Payload = payloadLength > 0 ? br.ReadBytes(payloadLength) : Array.Empty<byte>();
                
                msg.IsAcknowledged = br.ReadBoolean();
                msg.RetryCount = br.ReadInt32();
                
                return msg;
            }
            catch
            {
                return null;
            }
        }
        
        /// <summary>
        /// Obtiene representación legible para debug.
        /// </summary>
        public override string ToString()
        {
            return $"CrossServerMessage [Type={MessageType}, From={SourceServerId}, To={DestinationServerId}, PayloadSize={Payload.Length}]";
        }
    }

    /// <summary>
    /// Tipos de mensajes cross-server.
    /// </summary>
    public enum CrossServerMessageType : byte
    {
        // Eventos
        EventCreated = 10,
        EventStarted = 11,
        EventEnded = 12,
        PlayerJoined = 13,
        PlayerLeft = 14,
        EventStatusSync = 15,
        
        // Matchmaking
        SearchEventRequest = 20,
        JoinEventRequest = 21,
        JoinEventResponse = 22,
        MatchFound = 23,
        MatchmakingCancel = 24,
        
        // Combat / Sync
        PlayerDamaged = 30,
        PlayerKilled = 31,
        PlayerHealed = 32,
        BuffApplied = 33,
        BuffRemoved = 34,
        SkillUsed = 35,
        
        // Sincronización
        SyncPlayerPosition = 40,
        SyncPlayerStats = 41,
        SyncEventStatus = 42,
        SyncTeamStats = 43,
        
        // Leaderboard
        UpdateLeaderboard = 50,
        QueryLeaderboard = 51,
        
        // Admin
        EventCancelled = 60,
        ServerShutdown = 61,
        HealthCheck = 62,
        HealthCheckAck = 63,
        
        // Respuestas
        Success = 200,
        Error = 201,
        Acknowledge = 202
    }
}