using DungeonGame.Entities.Interfaces;
using DungeonGame.Items.Interfaces;

namespace DungeonGame.Items;

public class SmallHealingPotion : IConsumable
{
    private readonly int _healAmount = 15;
    
    public void Use(ICombatant player)
    {
        player.Heal(_healAmount);
    }
    
    public string Name => "Small Healing Potion";
}