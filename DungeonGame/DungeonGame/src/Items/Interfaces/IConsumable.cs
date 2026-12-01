using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Items.Interfaces;

public interface IConsumable : IItem
{
    void Use(ICombatant user);
}