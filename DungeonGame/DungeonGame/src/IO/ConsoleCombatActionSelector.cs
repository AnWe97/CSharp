using DungeonGame.Combat;
using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;

namespace DungeonGame.IO;

public class ConsoleCombatActionSelector : ICombatActionSelector
{
    private readonly IGameLogger _logger;

    public ConsoleCombatActionSelector(IGameLogger logger)
    {
        _logger = logger;
    }
    public CombatAction SelectAction()
    {
        _logger.Log("(1) Attack.");
        _logger.Log("(2) Use Item.");
        
        while (true)
        {
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return CombatAction.Attack;
                case "2":
                    return CombatAction.UseItem;
                default:
                    _logger.Log("Invalid choice.");
                    break;
            }
        }
    }
}