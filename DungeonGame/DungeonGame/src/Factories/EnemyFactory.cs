using DungeonGame.Combat;
using DungeonGame.Combat.Interfaces;
using DungeonGame.Core;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities;
using DungeonGame.Entities.Interfaces;
using DungeonGame.Factories.Interfaces;

namespace DungeonGame.Factories;

public class EnemyFactory : IEnemyFactory
{
    private readonly GameBalanceSettings _settings;
    private readonly IGameLogger _logger;

    public EnemyFactory(GameBalanceSettings settings, IGameLogger logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public ICombatant CreateEnemy(EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Orc:
                int orcAttack = Random.Shared.Next(_settings.OrcMinAttackDamage, _settings.OrcMaxAttackDamage + 1);
                int orcGold = Random.Shared.Next(_settings.OrcMinGold, _settings.OrcMaxGold + 1);

                return new Orc(
                    _settings.OrcMaxHealth,
                    new LightAttack(
                        orcAttack,
                        _logger,
                        _settings.OrcMissChance,
                        _settings.OrcCritChance,
                        _settings.OrcCritDamage),
                    orcGold);

            case EnemyType.OrcQueen:
                var queenAttacks = new List<IAttack>
                {
                    new LightAttack(
                        _settings.OrcQueenLightAttackDamage,
                        _logger,
                        _settings.OrcQueenLightMissChance,
                        _settings.OrcQueenCritChance,
                        _settings.OrcQueenCritDamage),
                    new HeavyAttack(
                        _settings.OrcQueenHeavyAttackDamage,
                        _logger,
                        _settings.OrcQueenHeavyMissChance,
                        _settings.OrcQueenCritChance,
                        _settings.OrcQueenCritDamage)
                };
                return new OrcQueen(_settings.OrcQueenMaxHealth, queenAttacks, _settings.OrcQueenGold);

            default:
                throw new ArgumentOutOfRangeException(nameof(type));
        }
    }
}