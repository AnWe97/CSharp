using DungeonGame.Combat.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Combat.AbstractClasses;

public abstract class AttackBase : IAttack
{
    protected int attackMissChance { get; set; }
    protected int attackCritChance { get; set; }
    protected int attackCritDamage { get; set; }

    protected AttackBase(int attackMissChance, int attackCritChance, int attackCritDamage)
    {
        this.attackMissChance = attackMissChance;
        this.attackCritChance = attackCritChance;
        this.attackCritDamage = attackCritDamage;
    }

    public abstract string Name { get; }

    public abstract void Execute(ICombatant attacker, ICombatant target);

    protected int CalculateDamage(int baseDamage, out bool isCrit)
    {
        isCrit = false;

        int missRoll = Random.Shared.Next(0, 100);
        if (missRoll < attackMissChance)
        {
            return -1;
        }

        int critRoll = Random.Shared.Next(0, 100);
        if (critRoll < attackCritChance)
        {
            isCrit = true;
            return attackCritDamage;
        }

        return baseDamage;
    }
}