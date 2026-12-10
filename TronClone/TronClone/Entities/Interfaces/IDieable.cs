namespace TronClone.Entities.Interfaces;

public interface IDieable
{
    void Die();
    bool IsAlive { get; }
}