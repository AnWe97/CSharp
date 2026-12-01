using DungeonGame.Combat.AbstractClasses;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Combat;

public class HeavyAttack : AttackBase
{
    private int _baseDamage;
    private IGameLogger _logger;

    public HeavyAttack(int baseDamage, IGameLogger logger, int attackMissChance, int attackCritChance, int attackCritDamage)
        : base(attackMissChance, attackCritChance, attackCritDamage)
    {
        _baseDamage = baseDamage;
        _logger = logger;
    }

    public override void Execute(ICombatant attacker, ICombatant target)
    {
        int damage = CalculateDamage(_baseDamage, out bool isCrit);

        if (damage < 0)
        {
            _logger.Log($"{attacker.Name} misses {target.Name} with a heavy attack.");
        }
        else
        {
            target.TakeDamage(damage);

            if (isCrit)
            {
                _logger.Log($"{attacker.Name} crits {target.Name} for {damage} damage.");
            }
            else
            {
                _logger.Log($"{attacker.Name} hits {target.Name} for {damage} damage.");
            }

            _logger.Log($"{target.Name} has {target.Health} health left.");
        }
    }

    public override string Name => "Heavy Attack";
}