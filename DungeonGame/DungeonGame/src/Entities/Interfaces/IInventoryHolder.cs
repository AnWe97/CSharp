using DungeonGame.Items.Interfaces;

namespace DungeonGame.Entities.Interfaces;

public interface IInventoryHolder
{
    IReadOnlyList<IItem> Items { get; }
    void AddItem(IItem item);
    void RemoveItem(IItem item);
}