using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;
using DungeonGame.Items.Interfaces;
using DungeonGame.Services.Interfaces;

namespace DungeonGame.Services;

public class ItemUsageService : IItemUsageService
{
    private readonly IItemSelector _itemSelector;
    private readonly IGameLogger _logger;
    
    public ItemUsageService(IItemSelector itemSelector, IGameLogger logger)
    {
        _itemSelector = itemSelector;
        _logger = logger;
    }
    
    public bool UseItem(ICombatant user)
    {
        if (user is IInventoryHolder inventoryHolder)
        {
            IItem? selectedItem = _itemSelector.SelectItem(inventoryHolder.Items);
            
            if (selectedItem is IConsumable consumable)
            {
                consumable.Use(user);
                inventoryHolder.RemoveItem(selectedItem);
                _logger.Log($"{user.Name} used {selectedItem.Name}.");
                return true;
            }
        }

        return false;
    }
}