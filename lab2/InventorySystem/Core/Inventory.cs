using InventorySystem.Core.Items;

namespace InventorySystem.Core.Inventory;

public class PlayerInventory
{
    private readonly List<Item> _items;

    public PlayerInventory()
    {
        _items = new List<Item>();
    }

    public void AddItem(Item item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));

        _items.Add(item);
        Console.WriteLine($"{item.Name} (ID: {item.Id}) добавлен в инвентарь.");
    }

    public void RemoveItem(Guid id)
    {
        var item = GetItem(id);
        _items.Remove(item);
        Console.WriteLine($"{item.Name} (ID: {item.Id}) удалён из инвентаря.");
    }

    public Item GetItem(Guid id)
    {
        return _items.Find(i => i.Id == id) ?? throw new Exception("Item not found");
    }

    public void UseItem(Guid id)
    {
        var item = GetItem(id);
        item.Use();
    }

    public void EquipItem(Guid id)
    {
        var item = GetItem(id);
        item.Equip();
    }

    public void UnequipItem(Guid id)
    {
        var item = GetItem(id);
        item.Unequip();
    }

    public void UpgradeItem(Guid id)
    {
        var item = GetItem(id);
        item.Upgrade();
    }

    public void ShowInventory()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }
        Console.WriteLine("Инвентарь игрока:");
        foreach (var item in _items)
        {
            item.ShowStatus();
            Console.WriteLine("----------------------");
        }
    }
}

