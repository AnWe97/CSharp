using DungeonGame.Combat.Interfaces;
using DungeonGame.Entities.Interfaces;
using DungeonGame.Items.Interfaces;

namespace DungeonGame.Entities;

public class Player : ICombatant, IInventoryHolder, IGoldHolder
{
    public int Health { get; private set; }
    public int Gold { get; private set; }
    private readonly List<IItem> _items;
    private readonly List<IAttack> _attacks;
    private readonly IAttackSelector _attackSelector;

    public Player(int health, List<IItem> items, List<IAttack> attacks, IAttackSelector attackSelector)
    {
        Health = health;
        MaxHealth = health;
        Gold = 0;
        _items =  items;
        _attacks = attacks;
        _attackSelector = attackSelector;
    }
    public IReadOnlyList<IItem> Items => _items;
    public int MaxHealth { get; }
    public bool IsStunned { get; set; }
    public string Name => "Manfred";
    public bool IsAlive => Health > 0;
    
    public void TakeDamage(int damageAmount)
    {
        Health = Math.Max(0, Health - damageAmount);
    }

    public void AddGold(int amount)
    {
        Gold += amount;
    }

    public void Attack(ICombatant target)
    {
        IAttack chosenAttack = _attackSelector.SelectAttack(_attacks);
        chosenAttack.Execute(this, target);
    }
    
    public void Heal(int healAmount)
    {
        Health = Math.Min(Health + healAmount, MaxHealth);
    }

    public void AddItem(IItem item)
    {
        _items.Add(item);
    }

    public void RemoveItem(IItem item)
    {
        _items.Remove(item);
    }
}
