using DungeonGame.Combat.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Entities;

public class OrcQueen : ICombatant, ILootable
{
    
    public int Health { get; private set; }
    public int GoldAmount { get; }
    private readonly List<IAttack> _attacks;
     public int MaxHealth { get; }
    public bool IsStunned { get; set; }
    public string Name => "Orc Queen";
    public bool IsAlive => Health > 0;

    public OrcQueen(int health, List<IAttack> attacks, int goldAmount)
    {
        Health = health;
        MaxHealth = health;
        _attacks = attacks;
        GoldAmount = goldAmount;
    }
   
    public void TakeDamage(int damageAmount)
    {
        Health = Math.Max(0, Health - damageAmount);
    }

    public void Attack(ICombatant target)
    {
        IAttack chosenAttack = _attacks[Random.Shared.Next(0, _attacks.Count)];
        chosenAttack.Execute(this, target);
    }
    
    public void Heal(int healAmount)
    {
        Health = Math.Min(Health + healAmount, MaxHealth);
    }
}
