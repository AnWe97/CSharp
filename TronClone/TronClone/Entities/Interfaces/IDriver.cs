using TronClone.Core;

namespace TronClone.Entities.Interfaces;

public interface IDriver
{
    string Sign { get; }
    int XCoordinate { get; set; }
    int YCoordinate { get; set; }
    Direction CurrentDirection { get; set; }
}