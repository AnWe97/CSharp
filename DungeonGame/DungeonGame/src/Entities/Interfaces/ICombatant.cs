namespace DungeonGame.Entities.Interfaces;

public interface ICombatant : IAttacker, IDamageable, IHealable
{
    int MaxHealth { get; }
}