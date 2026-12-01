using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;
using DungeonGame.Services.Interfaces;

namespace DungeonGame.Combat;

public class BattleSystem
{
    private readonly IGameLogger _logger;
    private readonly ICombatActionSelector _actionSelector;
    private readonly IItemUsageService _itemUsageService;
    private readonly IStatusDisplay _statusDisplay;
    private readonly IEnemySelector _enemySelector;

    public BattleSystem(
        IGameLogger logger,
        ICombatActionSelector actionSelector,
        IItemUsageService itemUsageService,
        IStatusDisplay statusDisplay,
        IEnemySelector enemySelector
        )
    {
        _logger = logger;
        _actionSelector = actionSelector;
        _itemUsageService = itemUsageService;
        _statusDisplay = statusDisplay;
        _enemySelector = enemySelector;
    }

    public void Battle(ICombatant player, List<ICombatant> enemies, string roomName)
    {
        if (enemies.Count == 0)
        {
            _logger.Log("The room is empty.");
            _logger.NextTurn();
            return;
        }
        
        while (player.IsAlive && enemies.Count > 0)
        {
            _logger.Clear();
            _statusDisplay.ShowCombatStatus(player, enemies, roomName);
            
            
            if (player.IsStunned)
            {
                _logger.Log($"{player.Name} is stunned.");
                player.IsStunned = false;
            }
            else
            {
                bool turnCompleted = false;
                
                while (!turnCompleted)
                {
                    CombatAction action = _actionSelector.SelectAction();

                    if (action == CombatAction.Attack)
                    {
                        ICombatant? enemy = _enemySelector.SelectEnemy(enemies);

                        if (enemy == null)
                        {
                            continue;
                        }
                        
                        player.Attack(enemy);
                        turnCompleted = true;
                        
                        if (!enemy.IsAlive)
                        {
                            if (enemy is ILootable lootable && player is IGoldHolder goldHolder)
                            {
                                _logger.Log($"{player.Name} got {lootable.GoldAmount} Gold.");
                                goldHolder.AddGold(lootable.GoldAmount);
                            }

                            enemies.Remove(enemy);
                        }
                        
                    }else if (action == CombatAction.UseItem)
                    {
                        turnCompleted = _itemUsageService.UseItem(player);
                    }
                }
            }

            foreach (var currentEnemy in enemies)
            {
                if (currentEnemy.IsStunned)
                {
                    _logger.Log($"{currentEnemy.Name} is stunned.");
                    currentEnemy.IsStunned = false;
                }
                else
                {
                    currentEnemy.Attack(player);

                    if (!player.IsAlive)
                    {
                        break;
                    }
                }
            }
            
            _logger.NextTurn();
        }
    }
}