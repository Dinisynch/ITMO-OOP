namespace InventorySystem.Core.Items;

public class WeaponItem : UpgradableItem
{
    public int Damage { get; private set; }

    public WeaponItem(string name, int damage, string description,  int level) : base(name, ItemType.Weapon, description, level)
    {
        Damage = damage;
    }

    public override void ApplyUpgrade()
    {
        Damage += 5;
        Console.WriteLine($"Damage increased to {Damage}");
    }

    public override bool CanEquip() => true;
    
}
