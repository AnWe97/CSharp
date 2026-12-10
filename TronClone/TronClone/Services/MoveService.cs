using TronClone.CLI;
using TronClone.Core;
using TronClone.Entities.Interfaces;
using TronClone.Services.Interfaces;

namespace TronClone.Services;

public class MoveService : IMoveService
{
    public void Move(IDriver player, IPlayField playField)
    {
        switch (player.CurrentDirection)
        {
            case Direction.Right:
            {
                player.XCoordinate += 1;
                break;
            }
            case Direction.Left:
            {
                player.XCoordinate -= 1;
                break;
            }
            case Direction.Up:
            {
                player.YCoordinate -= 1;
                break;
            }
            case Direction.Down:
            {
                player.YCoordinate += 1;
                break;
            }
        }

        playField.Field[player.YCoordinate, player.XCoordinate] = player.Sign;
    }
}