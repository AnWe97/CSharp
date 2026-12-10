using TronClone.IO.Interfaces;

namespace TronClone.IO;

public class Logger : ILogger
{
    public void Space()
    {
        Console.WriteLine();
    }

    public void Clear()
    {
        Console.SetCursorPosition(0, 0);
    }

    public void Log(string message)
    {
        Console.Write(message);
    }

    public void RemoveCursor()
    {
        Console.CursorVisible = false;
    }
}
