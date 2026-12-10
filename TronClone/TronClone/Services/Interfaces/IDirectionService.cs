using TronClone.Core;
using TronClone.Entities;

namespace TronClone.Services.Interfaces;

public interface IDirectionService
{
    void ChooseDirection(List<Player> players);
}