using DungeonGame.Entities.Interfaces;

namespace DungeonGame.World.Interfaces;
public interface IRoom
{
    void Enter(ICombatant player);
    string Name { get; }
}