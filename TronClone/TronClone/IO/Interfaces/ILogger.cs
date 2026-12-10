namespace TronClone.IO.Interfaces;

public interface ILogger
{
    void Log(string message);
    void Space();
    void Clear();
    void RemoveCursor();
}
