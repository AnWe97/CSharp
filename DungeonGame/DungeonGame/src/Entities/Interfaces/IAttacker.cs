namespace DungeonGame.Entities.Interfaces;

public interface IAttacker
{
    string Name {get;}
    void Attack(ICombatant target);
    bool IsStunned { get; set; }
}