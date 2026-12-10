using TronClone.CLI;
using TronClone.Core;
using TronClone.Entities.Interfaces;

namespace TronClone.Services.Interfaces;

public interface IMoveService
{
    void Move(IDriver player, IPlayField playField);
}