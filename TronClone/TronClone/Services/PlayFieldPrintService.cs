using System.Text;
using TronClone.CLI;
using TronClone.IO.Interfaces;

namespace TronClone.Services;

public class PlayFieldPrintService : IPlayFieldPrintService
{
    private readonly ILogger _logger;

    public PlayFieldPrintService(ILogger logger)
    {
        _logger = logger;
    }

    public void PrintPlayField(IPlayField playField)
    {
        var sb = new StringBuilder();

        for (int i = 0; i < playField.Field.GetLength(0); i++)
        {
            for (int j = 0; j < playField.Field.GetLength(1); j++)
            {
                sb.Append(playField.Field[i, j]);
            }

            sb.AppendLine();
        }
        _logger.Log(sb.ToString());
    }
}