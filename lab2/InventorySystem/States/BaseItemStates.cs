using InventorySystem.Core.Items;

namespace InventorySystem.States;

public class InInventoryState : IItemBaseState
{
    private Item _item;

    public InInventoryState(Item item)
    {
        _item = item;
    }

    public string StateName => "InInventory";

    public void Equip()
    {
        if (_item.CanEquip())
        {
            _item.SetBaseState(new EquippedState(_item));
            Console.WriteLine($"{_item.Name} экипирован.");
        }
    }

    public void Unequip()
    {
        Console.WriteLine($"{_item.Name} не экипорован.");
    }

    public void Use()
    {
        if (_item.CanUse())
        {
            _item.SetBaseState(new UsedState(_item));
            Console.WriteLine($"{_item.Name} использован.");
        }
    }
}

public class EquippedState : IItemBaseState
{
    private Item _item;

    public EquippedState(Item item)
    {
        _item = item;
    }

    public string StateName => "Equipped";

    public void Equip()
    {
        Console.WriteLine($"{_item.Name} уже экипирован.");
    }

    public void Unequip()
    {
        _item.SetBaseState(new InInventoryState(_item));
        Console.WriteLine($"{_item.Name} разыкипирован.");
    }

    public void Use()
    {
        if (_item.CanEquip())
        {
            _item.SetBaseState(new UsedState(_item));
            Console.WriteLine($"{_item.Name} использован.");
        }
    }
}

public class UsedState : IItemBaseState
{
    private Item _item;

    public UsedState(Item item)
    {
        _item = item;
    }

    public string StateName => "Used";

    public void Equip()
    {
        Console.WriteLine($"{_item.Name} не может быть экипирован.");
    }

    public void Unequip()
    {
        Console.WriteLine($"{_item.Name} не может быть разыкипирован.");
    }

    public void Use()
    {
        Console.WriteLine($"{_item.Name} уже использован.");
    }
}
