using DungeonGame.Core.Interfaces;

namespace DungeonGame.IO;

public class ConsoleLogger : IGameLogger
{
    public void Log(string message)
    {
        Console.WriteLine(message);
    }

    public void NextTurn()
    {
        Console.WriteLine("Press enter to continue...");
        Console.ReadLine();
    }
}