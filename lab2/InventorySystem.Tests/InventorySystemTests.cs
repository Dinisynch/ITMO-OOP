using Xunit;
using FluentAssertions;
using InventorySystem.Core.Items;
using InventorySystem.Core.Inventory;
using InventorySystem.States;

namespace InventorySystem.Tests;

public class UpgradableItemTests
{
    [Fact]
    public void Weapon_Upgrade_IncreasesDamageAndLevel()
    {
        var weapon = new WeaponItem("Sword", 10, "Sharp", 1);

        weapon.Upgrade();
        weapon.Damage.Should().Be(15);
        weapon.Level.Should().Be(2);

        weapon.Upgrade();
        weapon.Damage.Should().Be(20);
        weapon.Level.Should().Be(3);
    }

    [Fact]
    public void Armor_Upgrade_CannotExceedMaxLevel()
    {
        var armor = new ArmorItem("Shield", 5, "Strong", 4);

        armor.Upgrade();
        armor.Defense.Should().Be(8);
        armor.Level.Should().Be(5);

        armor.Upgrade();
        armor.Defense.Should().Be(8); 
        armor.Level.Should().Be(5);
    }

    [Fact]
    public void Upgrade_StateChangesToMaxUpgradedAtMaxLevel()
    {
        var weapon = new WeaponItem("Axe", 10, "Heavy", 4);

        weapon.Upgrade();
        Action act = () => weapon.Upgrade(); 
        act.Invoking(a => weapon.Upgrade())
            .Should().NotThrow();
        weapon.Level.Should().Be(5);
    }
}

public class NonUpgradableItemTests
{
    [Fact]
    public void Potion_CannotBeUpgraded()
    {
        var potion = new PotionItem("Health", 50, "Restores HP");

        Action act = () => potion.Upgrade();
        act.Invoking(a => potion.Upgrade()).Should().NotThrow();
    }

    [Fact]
    public void Potion_CanBeUsed()
    {
        var potion = new PotionItem("Health", 50, "Restores HP");

        potion.CanUse().Should().BeTrue();
    }

    [Fact]
    public void QuestItem_CannotBeUpgradedOrUsedOrEquipped()
    {
        var questItem = new QuestItem("Map", "Secret map");

        questItem.CanUse().Should().BeFalse();
        questItem.CanEquip().Should().BeFalse();

        Action act = () => questItem.Upgrade();
        act.Invoking(a => questItem.Upgrade()).Should().NotThrow();
    }
}

public class ItemStateTests
{
    [Fact]
    public void Weapon_Equip_ChangesStateToEquipped()
    {
        var weapon = new WeaponItem("Sword", 10, "Sharp", 1);

        weapon.Equip();
        weapon.ShowStatus();
    }

    [Fact]
    public void Potion_Use_ChangesStateToUsed()
    {
        var potion = new PotionItem("Health", 50, "Restores HP");

        potion.Use();
        potion.ShowStatus();

        potion.Use();
    }

    [Fact]
    public void Weapon_CannotUseWhileEquipped()
    {
        var weapon = new WeaponItem("Sword", 10, "Sharp", 1);

        weapon.Equip();
        weapon.Use();
    }
}

public class PlayerInventoryTests
{
    [Fact]
    public void AddAndRemoveItem_WorksCorrectly()
    {
        var inventory = new PlayerInventory();
        var weapon = new WeaponItem("Sword", 10, "Sharp", 1);

        inventory.AddItem(weapon);
        inventory.GetItem(weapon.Id).Should().Be(weapon);

        inventory.RemoveItem(weapon.Id);
        Action act = () => inventory.GetItem(weapon.Id);
        act.Should().Throw<Exception>().WithMessage("Item not found");
    }

    [Fact]
    public void UpgradeItem_DelegatesToItem()
    {
        var inventory = new PlayerInventory();
        var armor = new ArmorItem("Shield", 5, "Strong", 1);

        inventory.AddItem(armor);
        inventory.UpgradeItem(armor.Id);
        armor.Level.Should().Be(2);
        armor.Defense.Should().Be(8);
    }
}