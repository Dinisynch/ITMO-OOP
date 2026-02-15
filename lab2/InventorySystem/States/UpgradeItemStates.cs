using InventorySystem.Core.Items;


namespace InventorySystem.States;

public class MaxUpgradedState : IItemUpgradeState
{
    private readonly UpgradableItem _item;
    public string StateName => "MaxUpgraded";

    public MaxUpgradedState(UpgradableItem item)
    {
        _item = item;
    }

    public void Upgrade()
    {
        Console.WriteLine($"{_item.Name} уже достиг максимального уровня апгрейда.");
    }
}

public class UpgradeableState : IItemUpgradeState
{
    private readonly UpgradableItem _item;
    public string StateName => "Upgradeable";

    public UpgradeableState(UpgradableItem item)
    {
        _item = item;
    }

    public void Upgrade()
    {
        _item.ApplyUpgrade();
        _item.IncreaseLevel();
    }
}
