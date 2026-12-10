using TronClone.CLI;
using TronClone.Entities;

namespace TronClone.Services.Interfaces;

public interface IFieldCheckService
{
    bool CheckFieldValid(Player player, IPlayField playField);
}