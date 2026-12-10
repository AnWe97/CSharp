using System.Collections;

namespace TronClone.CLI;

public class PlayField : IPlayField
{
    private readonly string[,] _playField;
    public PlayField(string[,] field)
    {
        _playField =  field;
    }
    
    public string[,] Field => _playField;
}