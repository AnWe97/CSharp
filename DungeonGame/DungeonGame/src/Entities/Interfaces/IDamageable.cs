namespace DungeonGame.Entities.Interfaces;

public interface IDamageable
{
    void TakeDamage(int damageAmount);
    bool IsAlive {get;}
    int Health {get;}
}