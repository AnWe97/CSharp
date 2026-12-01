using DungeonGame.World.Interfaces;

namespace DungeonGame.Factories.Interfaces;

public interface IRoomFactory
{
    IRoom CreateRoom(RoomType type);
}