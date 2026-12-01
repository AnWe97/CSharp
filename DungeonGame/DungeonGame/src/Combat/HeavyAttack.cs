using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Combat;

public class HeavyAttack : IAttack
{
    private int _baseDamage;
    private IGameLogger  _logger;

    public HeavyAttack(int baseDamage,  IGameLogger logger)
    {
        _baseDamage = baseDamage;
        _logger = logger;
    }

    public void Execute(ICombatant attacker, ICombatant target)
    {
        int damage = Random.Shared.Next(_baseDamage, (_baseDamage * 3) + 1);
        target.TakeDamage(damage);
        _logger.Log($"{attacker.Name} hits {target.Name} for  {damage} damage.");
        _logger.Log($"{target.Name} has {target.Health} health left.");
        _logger.Log($"{attacker.Name} is stunned from the heavy attack.");
        attacker.IsStunned = true;
    }
    
    public string Name => "Heavy Attack";
}