using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Combat.Interfaces;

public interface IEnemySelector
{
    ICombatant? SelectEnemy(IReadOnlyList<ICombatant> enemies);
}