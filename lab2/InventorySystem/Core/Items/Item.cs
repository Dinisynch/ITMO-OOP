using InventorySystem.States;

namespace InventorySystem.Core.Items;

public abstract class Item
{
    public Guid Id { get; }
    public string Name { get; protected set; }
    public ItemType Type { get; protected set; }
    public string Description { get; protected set; }

    protected IItemBaseState _baseState;

    protected Item(string name, ItemType type, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Type = type;
        Description = description;

        _baseState = new InInventoryState(this);
    }

    public void SetBaseState(IItemBaseState state) => _baseState = state;

    public void Equip() => _baseState.Equip();
    public void Unequip() => _baseState.Unequip();
    public void Use() => _baseState.Use();

    public virtual void Upgrade()
    {
        Console.WriteLine($"{Name} не может быть улучшен.");
    }

    public virtual void ShowStatus()
    {
        Console.WriteLine($"Предмет: {Name}, Тип: {Type}");
        Console.WriteLine($"Состояние: {_baseState.StateName}");
        Console.WriteLine(Description);
    }

    public virtual bool CanEquip() => false;
    public virtual bool CanUse() => false;
}
public abstract class UpgradableItem : Item
{
    protected const int MaxLevel = 5;
    public int Level { get; protected set; } = 1;
    protected IItemUpgradeState _upgradeState;

    protected UpgradableItem(string name, ItemType type, string description, int level) : base(name, type, description)
    {
        Level = level;
        InitializeUpgradeState();
    }

    public void SetUpgradeState(IItemUpgradeState state) => _upgradeState = state;
    public override void Upgrade() => _upgradeState.Upgrade();
    public abstract void ApplyUpgrade();
    public override void ShowStatus()
    {
        Console.WriteLine($"Предмет: {Name}, Тип: {Type}, Уровень {Level}");
        Console.WriteLine($"Состояние: {_baseState.StateName}, {_upgradeState.StateName}");
        Console.WriteLine(Description);
    }

    private void InitializeUpgradeState()
    {
        if (Level >= MaxLevel)
            _upgradeState = new MaxUpgradedState(this);
        else
            _upgradeState = new UpgradeableState(this);
    }

    public void IncreaseLevel()
    {
        Level++;
        InitializeUpgradeState();
    }
}

public enum ItemType
{
    Weapon,
    Armor,
    Potion,
    Quest
}
