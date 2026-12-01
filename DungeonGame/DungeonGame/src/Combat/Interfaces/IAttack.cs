using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Combat.Interfaces;

public interface IAttack
{
    string Name { get; }
    void Execute(ICombatant attacker, ICombatant target);
}