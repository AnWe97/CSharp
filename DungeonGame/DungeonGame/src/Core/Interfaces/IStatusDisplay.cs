using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Core.Interfaces;

public interface IStatusDisplay
{
    void ShowStatus(ICombatant entity,  string roomName);
    void ShowCombatStatus(ICombatant player, IReadOnlyList<ICombatant> enemies, string roomName);
}