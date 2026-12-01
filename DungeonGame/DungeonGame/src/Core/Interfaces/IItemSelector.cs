using DungeonGame.Items.Interfaces;

namespace DungeonGame.Combat.Interfaces;

public interface IItemSelector
{
    IItem? SelectItem(IReadOnlyList<IItem> availableItems);
}