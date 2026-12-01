using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;
using DungeonGame.Items.Interfaces;

namespace DungeonGame.IO;

public class ConsoleItemSelector : IItemSelector
{
    private IGameLogger _logger;

    public ConsoleItemSelector(IGameLogger logger)
    {
        _logger = logger;
    }
    
    public IItem? SelectItem(IReadOnlyList<IItem> availableItems)
    {
        if (availableItems.Count == 0)
        {
            _logger.Log("Inventory empty.");
            _logger.NextTurn();
            return null;
        }

        int index = 1;
        
        _logger.Log("(0) Return");
        
        foreach (IItem item in availableItems)
        {
            _logger.Log($"({index}) {item.Name}");
            index++;
        }

        while (true)
        {
            string? choice = Console.ReadLine();
            
            if (choice == "0")
            {
                return null;
            }
            
            if (int.TryParse(choice, out int number) && number >= 1 && number <= availableItems.Count)
            {
                return availableItems[number - 1];
            }
            
            _logger.Log("Invalid choice.");
        }
    }
}