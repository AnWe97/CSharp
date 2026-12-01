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
    private readonly IEnemySelector _enemySelector;
    
    public ItemUsageService(IItemSelector itemSelector, IGameLogger logger, IEnemySelector enemySelector)
    {
        _itemSelector = itemSelector;
        _logger = logger;
        _enemySelector = enemySelector;
    }
    
    public bool UseItem(ICombatant? user, List<ICombatant> enemies)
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
            if (selectedItem is IThrowable throwable)
            {
                if (enemies.Count > 0)
                {
                    ICombatant? target = _enemySelector.SelectEnemy(enemies);

                    if (target != null)
                    {
                        throwable.Use(target);
                        inventoryHolder.RemoveItem(selectedItem);
                        _logger.Log($"{user.Name} threw {selectedItem.Name} at {target.Name}!");
                        _logger.Log($"{target.Name} took {throwable.Damage} damage.");
                        return true;
                    }
                }
                else
                {
                    _logger.Log("There are no targets to throw at.");
                    _logger.NextTurn();
                }
            }
        }

        return false;
    }
}