using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;
using DungeonGame.Services.Interfaces;
using DungeonGame.World.Interfaces;

namespace DungeonGame.Core;

public class GameEngine
{
    private List<IRoom> _rooms;
    private readonly IGameLogger _logger;
    private readonly IItemUsageService _itemUsageService;
    private readonly IDungeonActionSelector _actionSelector;
    private readonly IStatusDisplay _statusDisplay;

    public GameEngine(
        List<IRoom> rooms, 
        IGameLogger logger, 
        IItemUsageService itemUsageService,  
        IDungeonActionSelector actionSelector,
        IStatusDisplay statusDisplay
        )
    {
        _rooms = rooms;
        _logger = logger;
        _itemUsageService = itemUsageService;
        _actionSelector = actionSelector;
        _statusDisplay = statusDisplay;
    }
    
    public void Run(ICombatant player)
    {
        bool leftDungeon = false;

        foreach (IRoom room in _rooms)
        {
            room.Enter(player);

            if (!player.IsAlive)
            {
                _logger.Clear();
                _logger.Log($"{player.Name} is dead. Game over.");
                _logger.NextTurn();
                break;
            }
            
            _logger.Clear();
            _logger.Log("Room cleared.");
            
            bool proceed = false;

            while (!proceed)
            {
                _statusDisplay.ShowStatus(player, room.Name);
                
                DungeonAction action = _actionSelector.SelectAction();

                if (action == DungeonAction.Continue)
                {
                    proceed = true;
                    _logger.NextTurn();
                }
                else if (action == DungeonAction.UseItem)
                {
                    _itemUsageService.UseItem(player, new List<ICombatant>());
                }
                else if (action == DungeonAction.LeaveDungeon)
                {
                    leftDungeon = true;
                    break;
                }
            }

            if (leftDungeon)
            {
                break;
            }
        }
        
        if (player.IsAlive)
        {
            _logger.Clear();
            _logger.Log(leftDungeon 
                ? "You left the dungeon alive!" 
                : "Congratulations, you killed all enemies!");
            
            if (player is IGoldHolder goldHolder)
            {
                _logger.Log($"You managed to get {goldHolder.Gold} Gold.");
            }
            
            _logger.NextTurn();
        }
    }
}
