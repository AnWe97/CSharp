using DungeonGame.Core;
using DungeonGame.Core.Interfaces;

namespace DungeonGame.IO;

public class ConsoleDungeonActionSelector : IDungeonActionSelector
{
    private readonly IGameLogger _logger;

    public ConsoleDungeonActionSelector(IGameLogger logger)
    {
        _logger = logger;
    }
    
    public DungeonAction SelectAction()
    {
        _logger.Log("(1) Use Item");
        _logger.Log("(2) Continue");
        _logger.Log("(3) Leave Dungeon");

        while (true)
        {
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return DungeonAction.UseItem;
                case "2":
                    return DungeonAction.Continue;
                case "3":
                    return DungeonAction.LeaveDungeon;
                default:
                    _logger.Log("Invalid choice.");
                    break;
            }
        }
    }
}