namespace InventorySystem.States;

public interface IItemBaseState
{
    string StateName { get; }
    void Equip();
    void Unequip();
    void Use();
}
public interface IItemUpgradeState
{
    string StateName { get; }
    void Upgrade();
}
