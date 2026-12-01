using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Factories.Interfaces;

public interface IEnemyFactory
{
    ICombatant CreateEnemy(EnemyType type);
}