using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Items.Interfaces;

public interface IThrowable
{
    void Use(ICombatant user, ICombatant target);
}