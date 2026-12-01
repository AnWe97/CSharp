using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.IO;

public class ConsoleCombatEnemySelector : IEnemySelector
{
    private readonly IGameLogger _logger;

    public ConsoleCombatEnemySelector(IGameLogger logger)
    {
        _logger = logger;
    }
    
    public ICombatant? SelectEnemy(IReadOnlyList<ICombatant> enemies)
    {
        if (enemies.Count == 0)
        {
            return null;
        }

        _logger.Log("Which enemy would you like to attack?");
        _logger.Log("(0) Return");

        for (int i = 0; i < enemies.Count; i++)
        {
            _logger.Log($"({i + 1}) {enemies[i].Name} ({enemies[i].Health}/{enemies[i].MaxHealth} HP)");
        }

        while (true)
        {
            string? choice = Console.ReadLine();

            if (choice == "0")
            {
                return null;
            }

            if (int.TryParse(choice, out int number) && number >= 1 && number <= enemies.Count)
            {
                return enemies[number - 1];
            }

            _logger.Log("Invalid choice.");
        }
    }

}