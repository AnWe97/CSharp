using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Items.Interfaces;

public interface IThrowable : IItem
{
    void Use(IDamageable target);
    int Damage { get; }
}