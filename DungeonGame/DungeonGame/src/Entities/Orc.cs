using DungeonGame.Combat.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Entities;

public class Orc : ICombatant, ILootable
{
    public int Health { get; private set; }
    public int GoldAmount { get;}
    private IAttack _attack;
    public int MaxHealth { get; }
    public bool IsStunned { get; set; }
    public string Name => "Orc";
    public bool IsAlive => Health > 0;

    public Orc(int health, IAttack attack, int goldAmount)
    {
        Health = health;
        MaxHealth = health;
        _attack = attack;
        GoldAmount = goldAmount;
    }    

    public void TakeDamage(int damageAmount)
    {
        Health = Math.Max(0, Health - damageAmount);
    }

    public void Attack(ICombatant target)
    {
        _attack.Execute(this, target);
    }

    public void Heal(int healAmount)
    {
        Health = Math.Min(Health + healAmount, MaxHealth);
    }
}
