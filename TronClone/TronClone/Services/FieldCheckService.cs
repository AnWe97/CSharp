using TronClone.CLI;
using TronClone.Core;
using TronClone.Entities;
using TronClone.Services.Interfaces;

namespace TronClone.Services;

public class FieldCheckService : IFieldCheckService
{
    public bool CheckFieldValid(Player player, IPlayField playField)
    {
        switch (player.CurrentDirection)
        {
            case Direction.Up:
                if (player.YCoordinate <= 0 || playField.Field[player.YCoordinate - 1, player.XCoordinate] != ".")
                {
                    return false;
                }
                break;

            case Direction.Down:
                if (player.YCoordinate >= playField.Field.GetLength(0) - 1 || playField.Field[player.YCoordinate + 1, player.XCoordinate] != ".")
                {
                    return false;
                }
                break;

            case Direction.Left:
                if (player.XCoordinate <= 0 || playField.Field[player.YCoordinate, player.XCoordinate - 1] != ".")
                {
                    return false;
                }
                break;

            case Direction.Right:
                if (player.XCoordinate >= playField.Field.GetLength(1) - 1 || playField.Field[player.YCoordinate, player.XCoordinate + 1] != ".")
                {
                    return false;
                }
                break;

            default:
                return false;
        }
        return true;
    }

}