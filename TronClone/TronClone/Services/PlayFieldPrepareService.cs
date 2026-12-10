using TronClone.Services.Interfaces;

namespace TronClone.Services;

public class PlayFieldPrepareService : IPlayFieldPrepareService
{

    public string[,] PreparePlayField(int width, int height)
    {
        string[,] playField = new string[height, width];
        
        for (int i = 0; i < playField.GetLength(0); i++)
        {
            for (int j = 0; j < playField.GetLength(1); j++)
            {
                playField[i, j] = ".";
            }
        }
        
        return playField;
    }
}