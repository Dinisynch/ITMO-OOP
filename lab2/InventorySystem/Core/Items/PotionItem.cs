namespace InventorySystem.Core.Items;

public class PotionItem : Item
{
    public int HealingAmount { get; }

    public PotionItem(string name, int healingAmount, string description) : base(name, ItemType.Potion, description)
    {
        HealingAmount = healingAmount;
    }

    public override bool CanUse() => true;
}
