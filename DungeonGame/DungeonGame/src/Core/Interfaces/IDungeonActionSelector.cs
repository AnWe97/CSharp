using DungeonGame.Combat.Interfaces;

namespace DungeonGame.Core.Interfaces;

public interface IDungeonActionSelector
{
    DungeonAction SelectAction();
}