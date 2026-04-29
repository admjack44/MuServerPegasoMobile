namespace MuPegaso.Shared.Entities
{
    public interface IGameEntity
    {
        int Id { get; set; }
        string Name { get; set; }
        short PosX { get; set; }
        short PosY { get; set; }
        int MapId { get; set; }

        void Update(long deltaTime); // El latido de la entidad
    }
}