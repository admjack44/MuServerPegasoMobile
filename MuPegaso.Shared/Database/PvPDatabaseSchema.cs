namespace MuPegaso.Shared.Database
{
    /// <summary>
    /// Schema SQL para sistema PvP 3v3.
    /// Ejecutar en base de datos central.
    /// </summary>
    public static class PvPDatabaseSchema
    {
        public const string CreateTablesSQL = @"
-- Tabla de eventos PvP
CREATE TABLE IF NOT EXISTS pvp_events (
    event_id INT PRIMARY KEY AUTO_INCREMENT,
    event_name VARCHAR(255) NOT NULL,
    event_type TINYINT NOT NULL,
    event_status TINYINT NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    scheduled_time DATETIME NOT NULL,
    start_time DATETIME,
    end_time DATETIME,
    duration_seconds INT DEFAULT 600,
    arena_map_id INT NOT NULL,
    arena_name VARCHAR(255),
    arena_start_x SMALLINT DEFAULT 0,
    arena_start_y SMALLINT DEFAULT 0,
    arena_radius INT DEFAULT 200,
    min_level INT DEFAULT 1,
    max_level INT DEFAULT 400,
    min_combat_power INT DEFAULT 0,
    max_combat_power INT DEFAULT 999999,
    zen_prize_base BIGINT DEFAULT 100000,
    zen_prize_win BIGINT DEFAULT 200000,
    diamond_prize_base INT DEFAULT 100,
    diamond_prize_win INT DEFAULT 250,
    experience_prize_base INT DEFAULT 50000,
    experience_prize_win INT DEFAULT 100000,
    winning_team_id INT DEFAULT -1,
    total_participants INT DEFAULT 0,
    total_damage_done BIGINT DEFAULT 0,
    has_pvp_protection BOOLEAN DEFAULT TRUE,
    is_cross_server BOOLEAN DEFAULT TRUE,
    INDEX idx_status (event_status),
    INDEX idx_scheduled (scheduled_time)
);

-- Tabla de equipos PvP
CREATE TABLE IF NOT EXISTS pvp_teams (
    team_id INT PRIMARY KEY AUTO_INCREMENT,
    event_id INT NOT NULL,
    team_name VARCHAR(255),
    leader_id INT NOT NULL,
    leader_name VARCHAR(255),
    leader_guild_id INT,
    leader_guild_name VARCHAR(255),
    kills INT DEFAULT 0,
    deaths INT DEFAULT 0,
    assists INT DEFAULT 0,
    damage_dealt BIGINT DEFAULT 0,
    damage_taken BIGINT DEFAULT 0,
    total_healing BIGINT DEFAULT 0,
    is_ready BOOLEAN DEFAULT FALSE,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (event_id) REFERENCES pvp_events(event_id) ON DELETE CASCADE,
    INDEX idx_event (event_id)
);

-- Tabla de participantes PvP
CREATE TABLE IF NOT EXISTS pvp_participants (
    participant_id INT PRIMARY KEY AUTO_INCREMENT,
    event_id INT NOT NULL,
    team_id INT NOT NULL,
    character_id INT NOT NULL,
    character_name VARCHAR(255) NOT NULL,
    character_class TINYINT NOT NULL,
    level INT NOT NULL,
    combat_power INT NOT NULL,
    guild_id INT,
    guild_name VARCHAR(255),
    server_id INT NOT NULL,
    kills INT DEFAULT 0,
    deaths INT DEFAULT 0,
    assists INT DEFAULT 0,
    damage_dealt BIGINT DEFAULT 0,
    damage_taken BIGINT DEFAULT 0,
    healing_done BIGINT DEFAULT 0,
    is_alive BOOLEAN DEFAULT TRUE,
    joined_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (event_id) REFERENCES pvp_events(event_id) ON DELETE CASCADE,
    FOREIGN KEY (team_id) REFERENCES pvp_teams(team_id) ON DELETE CASCADE,
    INDEX idx_character (character_id),
    INDEX idx_event (event_id),
    INDEX idx_team (team_id)
);

-- Tabla de leaderboard
CREATE TABLE IF NOT EXISTS pvp_leaderboard (
    rank INT PRIMARY KEY AUTO_INCREMENT,
    character_id INT NOT NULL UNIQUE,
    character_name VARCHAR(255) NOT NULL,
    character_class TINYINT NOT NULL,
    level INT NOT NULL,
    combat_power INT NOT NULL,
    guild_id INT,
    guild_name VARCHAR(255),
    server_id INT NOT NULL,
    total_wins INT DEFAULT 0,
    total_losses INT DEFAULT 0,
    total_kills INT DEFAULT 0,
    total_deaths INT DEFAULT 0,
    total_assists INT DEFAULT 0,
    kda DECIMAL(5, 2) DEFAULT 0,
    win_rate DECIMAL(5, 2) DEFAULT 0,
    total_damage BIGINT DEFAULT 0,
    season_points INT DEFAULT 0,
    last_updated DATETIME DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_character (character_id),
    INDEX idx_rank (rank),
    INDEX idx_season_points (season_points DESC)
);

-- Tabla de logs de eventos
CREATE TABLE IF NOT EXISTS pvp_event_logs (
    log_id INT PRIMARY KEY AUTO_INCREMENT,
    event_id INT NOT NULL,
    start_time DATETIME NOT NULL,
    end_time DATETIME,
    event_name VARCHAR(255),
    total_actions INT DEFAULT 0,
    total_damage BIGINT DEFAULT 0,
    total_kills INT DEFAULT 0,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (event_id) REFERENCES pvp_events(event_id) ON DELETE CASCADE,
    INDEX idx_event (event_id)
);

-- Tabla de acciones en eventos
CREATE TABLE IF NOT EXISTS pvp_event_actions (
    action_id INT PRIMARY KEY AUTO_INCREMENT,
    log_id INT NOT NULL,
    timestamp DATETIME NOT NULL,
    source_character_id INT NOT NULL,
    target_character_id INT NOT NULL,
    action_type TINYINT NOT NULL,
    value BIGINT NOT NULL,
    details VARCHAR(512),
    FOREIGN KEY (log_id) REFERENCES pvp_event_logs(log_id) ON DELETE CASCADE,
    INDEX idx_log (log_id),
    INDEX idx_timestamp (timestamp)
);

-- Tabla de cola de matchmaking
CREATE TABLE IF NOT EXISTS matchmaking_queues (
    queue_id INT PRIMARY KEY AUTO_INCREMENT,
    queue_name VARCHAR(255),
    event_type TINYINT NOT NULL,
    status TINYINT NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    min_level INT DEFAULT 1,
    max_level INT DEFAULT 400,
    min_combat_power INT DEFAULT 0,
    max_combat_power INT DEFAULT 999999,
    successful_matches INT DEFAULT 0,
    failed_matches INT DEFAULT 0,
    average_match_time DOUBLE DEFAULT 0,
    INDEX idx_status (status),
    INDEX idx_created (created_at)
);

-- Tabla de jugadores en cola
CREATE TABLE IF NOT EXISTS queued_players (
    queued_player_id INT PRIMARY KEY AUTO_INCREMENT,
    queue_id INT NOT NULL,
    character_id INT NOT NULL,
    character_name VARCHAR(255) NOT NULL,
    character_class TINYINT NOT NULL,
    level INT NOT NULL,
    combat_power INT NOT NULL,
    server_id INT NOT NULL,
    guild_id INT,
    guild_name VARCHAR(255),
    queued_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    win_rate INT DEFAULT 0,
    total_matches INT DEFAULT 0,
    FOREIGN KEY (queue_id) REFERENCES matchmaking_queues(queue_id) ON DELETE CASCADE,
    INDEX idx_queue (queue_id),
    INDEX idx_character (character_id),
    INDEX idx_queued_at (queued_at)
);

-- Tabla de mensajes cross-server
CREATE TABLE IF NOT EXISTS cross_server_messages (
    message_id INT PRIMARY KEY AUTO_INCREMENT,
    source_server_id INT NOT NULL,
    destination_server_id INT NOT NULL,
    message_type TINYINT NOT NULL,
    timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
    payload LONGBLOB,
    is_acknowledged BOOLEAN DEFAULT FALSE,
    retry_count INT DEFAULT 0,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_destination (destination_server_id),
    INDEX idx_acknowledged (is_acknowledged),
    INDEX idx_timestamp (timestamp)
);

-- Crear índices adicionales para performance
CREATE INDEX idx_pvp_events_status_time ON pvp_events(event_status, scheduled_time);
CREATE INDEX idx_pvp_participants_character_event ON pvp_participants(character_id, event_id);
CREATE INDEX idx_leaderboard_server_rank ON pvp_leaderboard(server_id, rank);
";
    }
}