using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;
using DungeonGame.Items.Interfaces;

namespace DungeonGame.Items;

public class Bomb : IThrowable
{
    public int Damage { get; }

    public Bomb(int damage)
        {
            Damage =  damage;
        }

    public void Use(IDamageable target)
    {
        target.TakeDamage(Damage);
    }

    public string Name => "Bombe";
}