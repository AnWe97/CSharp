namespace DungeonGame.Combat.Interfaces;

public interface IAttackSelector
{
    IAttack SelectAttack(List<IAttack> availableAttacks);
}