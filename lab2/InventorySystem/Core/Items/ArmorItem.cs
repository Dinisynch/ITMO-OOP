namespace InventorySystem.Core.Items;

public class ArmorItem : UpgradableItem
{
    public int Defense { get; private set; }

    public ArmorItem(string name, int defense, string description,  int level) : base(name, ItemType.Armor, description, level)
    {
        Defense = defense;
    }

    public override void ApplyUpgrade()
    {
        Defense += 3;
        Console.WriteLine($"Защита изменена на {Defense}");
    }

    public override bool CanEquip() => true;
}
