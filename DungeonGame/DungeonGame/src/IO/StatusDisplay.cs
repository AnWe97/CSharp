using DungeonGame.Core.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.IO;

public class StatusDisplay : IStatusDisplay
{
    private readonly IGameLogger _logger;

    public StatusDisplay(IGameLogger logger)
    {
        _logger = logger;
    }
    public void ShowCombatStatus(ICombatant player, IReadOnlyList<ICombatant> enemies, string roomName)
    {
        _logger.Log($"You are in {roomName}");
        _logger.Log($"{player.Name}: {player.Health}/{player.MaxHealth} HP");
        
        for (int i = 0; i < enemies.Count; i++)
        {
            _logger.Log($"({i + 1}) {enemies[i].Name} ({enemies[i].Health}/{enemies[i].MaxHealth} HP)");
        }
    }

    public void ShowStatus(ICombatant player, string roomName)
    {
        _logger.Log($"{roomName} is behind you.");
        _logger.Log($"{player.Name}: {player.Health}/{player.MaxHealth} HP");
        if (player is IGoldHolder goldHolder)
        {
            _logger.Log($"{player.Name} currently has {goldHolder.Gold} Gold.");
        }
    }
}