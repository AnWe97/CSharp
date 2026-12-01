using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Combat;

public class LightAttack : IAttack
{
    private int _baseDamage;
    private IGameLogger  _logger;

    public LightAttack(int baseDamage,  IGameLogger logger)
    {
        _baseDamage = baseDamage;
        _logger = logger;
    }

    public void Execute(ICombatant attacker, ICombatant target)
    {
        _logger.Log($"{attacker.Name} hits {target.Name} for  {_baseDamage} damage.");
        target.TakeDamage(_baseDamage);
        _logger.Log($"{target.Name} has {target.Health} health left.");
    }
    
    public string Name => "Light Attack";
}