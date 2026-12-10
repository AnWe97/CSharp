using TronClone.Core;
using TronClone.Entities.Interfaces;

namespace TronClone.Entities;

public class Player : IDriver, IDieable
{
    private readonly string _sign;
    private bool _isAlive;
    private int _playerIndex;
    
    public Player
    (
        string sign,
        bool isAlive,
        int xCoordinate,
        int yCoordinate,
        int playerIndex
    )
    
    {
        XCoordinate = xCoordinate;
        YCoordinate = yCoordinate;
        _sign = sign;
        _isAlive = isAlive;
        _playerIndex = playerIndex;
    }
    
    public bool IsAlive
    {
        get => _isAlive;
        set => _isAlive = value;
    }

    public string Sign => _sign;
    public int XCoordinate { get; set; }
    public int YCoordinate { get; set; }
    public Direction CurrentDirection { get; set; } = Direction.Right;
    public int PlayerIndex => _playerIndex;

    public void Die()
    {
        _isAlive = false;
    }
}