namespace DungeonGame.Core.Interfaces;

public interface IGameLogger
{
    void Log(string message);
    void NextTurn();
    void Clear() => Console.Clear();
}