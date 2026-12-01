using DungeonGame.Combat.Interfaces;
using DungeonGame.Entities.Interfaces;

namespace DungeonGame.Services.Interfaces;

public interface IItemUsageService
{
    bool UseItem(ICombatant user, List<ICombatant> enemies);
}