using DungeonGame.Combat.Interfaces;
using DungeonGame.Core.Interfaces;

namespace DungeonGame.IO;

public class ConsoleAttackSelector : IAttackSelector
{
    IGameLogger _logger;

    public ConsoleAttackSelector(IGameLogger logger)
    {
        _logger = logger;
    }
    
    public IAttack SelectAttack(List<IAttack> availableAttacks)
    {
        int index = 1;

        while (true)
        {
            _logger.Log("Which attack do you choose?:");
        
            foreach (IAttack attack in availableAttacks)
            {
                _logger.Log("(" + index + ") " + attack.Name);
                index++;
            }
            
            string? choice = Console.ReadLine();

            if (int.TryParse(choice, out int number) && number >= 1 && number <= availableAttacks.Count)
            {
                return availableAttacks[number - 1];
            }

            _logger.Log("Invalid choice.");
        }
    }
}