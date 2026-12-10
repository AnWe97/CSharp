using TronClone.Core;
using TronClone.Entities;
using TronClone.Services.Interfaces;

namespace TronClone.Services;

public class DirectionService : IDirectionService
{
    public void ChooseDirection(List<Player> players)
{
    Dictionary<int, Direction> tempDirections = new Dictionary<int, Direction>();
    foreach (var player in players)
    {
        tempDirections[player.PlayerIndex] = player.CurrentDirection;
    }

    while (Console.KeyAvailable)
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
        
        foreach (var player in players)
        {
            switch (keyInfo.Key)
            {
                // Player 1 WASD
                case ConsoleKey.W:
                    if (player.PlayerIndex == 1)
                    {
                        player.CurrentDirection = Direction.Up; 
                    } break;
                case ConsoleKey.S: 
                    if (player.PlayerIndex == 1)
                    {
                        player.CurrentDirection = Direction.Down; 
                    } break;
                case ConsoleKey.A: 
                    if (player.PlayerIndex == 1)
                    {
                        player.CurrentDirection = Direction.Left; 
                    } break;
                case ConsoleKey.D: 
                    if (player.PlayerIndex == 1)
                    {
                        player.CurrentDirection = Direction.Right; 
                    } break;

                // Player 2 (Arrows)
                case ConsoleKey.UpArrow:
                    if (player.PlayerIndex == 2)
                    {
                        player.CurrentDirection = Direction.Up; 
                    } break;
                case ConsoleKey.DownArrow:
                    if (player.PlayerIndex == 2)
                    {
                        player.CurrentDirection = Direction.Down; 
                    } break;
                case ConsoleKey.LeftArrow:
                    if (player.PlayerIndex == 2)
                    {
                        player.CurrentDirection = Direction.Left; 
                    } break;
                case ConsoleKey.RightArrow:
                    if (player.PlayerIndex == 2)
                    {
                        player.CurrentDirection = Direction.Right; 
                    } break;
            }
        }
    }

    // No 180° turns.
    foreach (var player in players)
    {
        Direction tempDirection = tempDirections[player.PlayerIndex];

        if (player.CurrentDirection == Direction.Right && tempDirection == Direction.Left)
        {
            player.CurrentDirection = tempDirection;
        }
        else if (player.CurrentDirection == Direction.Left && tempDirection == Direction.Right)
        {
            player.CurrentDirection = tempDirection;
        }
        else if (player.CurrentDirection == Direction.Up && tempDirection == Direction.Down)
        {
            player.CurrentDirection = tempDirection;
        }
        else if (player.CurrentDirection == Direction.Down && tempDirection == Direction.Up)
        {
            player.CurrentDirection = tempDirection;
        }
    }
}

}