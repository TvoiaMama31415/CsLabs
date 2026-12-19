
using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

public class CharacterTests
{
    // Тест преподавателя
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        var character = new Character("Mage", 100);

        character.TakeDamage(150);

        Assert.That(character.Health, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_SetsInitialValues()
    {
        var character = new Character("Aria", 100);

        Assert.That(character.Name, Is.EqualTo("Aria"));
        Assert.That(character.Health, Is.EqualTo(100));
        Assert.That(character.MaxHealth, Is.EqualTo(100));
        Assert.That(character.Level, Is.EqualTo(1));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void Constructor_RejectsEmptyName(string name)
    {
        Assert.Throws<ArgumentException>(
            () => new Character(name, 100));
    }

    [TestCase(0)]
    [TestCase(-100)]
    public void Constructor_RejectsInvalidMaxHealth(int health)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Character("Aria", health));
    }

    [Test]
    public void Constructor_RejectsInvalidInitialStats()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Character("Aria", "Mage", 100, 0, 0, 10, 5, 5));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Character("Aria", "Mage", 100, 1, -1, 10, 5, 5));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Character("Aria", "Mage", 100, 1, 0, -1, 5, 5));
    }

    [Test]
    public void TakeDamage_DecreasesHealth()
    {
        var character = new Character("Aria", 100);

        character.TakeDamage(30);

        Assert.That(character.Health, Is.EqualTo(70));
    }

    [Test]
    public void Heal_DoesNotExceedMaxHealth()
    {
        var character = new Character("Aria", 100);

        character.TakeDamage(30);
        character.Heal(int.MaxValue);

        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void Heal_IncreasesHealth()
    {
        var character = new Character("Aria", 100);

        character.TakeDamage(40);
        character.Heal(15);

        Assert.That(character.Health, Is.EqualTo(75));
    }

    [Test]
    public void NegativeAmounts_AreRejected()
    {
        var character = new Character("Aria", 100);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => character.TakeDamage(-10));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => character.Heal(-10));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => character.GainExperience(-10));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => character.GainGold(-10));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => character.SpendGold(-10));

        Assert.That(character.Health, Is.EqualTo(100));
        Assert.That(character.Gold, Is.EqualTo(0));
        Assert.That(character.Experience, Is.EqualTo(0));
    }

    [Test]
    public void GainExperience_AddsExperience()
    {
        var character = new Character("Aria", 100);

        character.GainExperience(40);
        character.GainExperience(20);

        Assert.That(character.Experience, Is.EqualTo(60));
    }

    [Test]
    public void GainAndSpendGold_ChangeBalance()
    {
        var character = new Character("Aria", 100);

        character.GainGold(100);
        character.SpendGold(35);

        Assert.That(character.Gold, Is.EqualTo(65));
    }

    [Test]
    public void SpendGold_RejectsInsufficientBalance()
    {
        var character = new Character("Aria", 100);

        character.GainGold(20);

        Assert.Throws<InvalidOperationException>(
            () => character.SpendGold(30));

        Assert.That(character.Gold, Is.EqualTo(20));
    }

    [Test]
    public void LevelUp_IncreasesLevel()
    {
        var character = new Character("Aria", 100);

        character.LevelUp();
        character.LevelUp();

        Assert.That(character.Level, Is.EqualTo(3));
        Assert.That(character.MaxHealth, Is.EqualTo(100));
    }

    [Test]
    public void Overflow_DoesNotCorruptState()
    {
        var character = new Character("Aria", 100);

        character.GainGold(int.MaxValue);
        character.GainExperience(int.MaxValue);

        Assert.Throws<OverflowException>(
            () => character.GainGold(1));

        Assert.Throws<OverflowException>(
            () => character.GainExperience(1));

        Assert.That(character.Gold, Is.EqualTo(int.MaxValue));

        Assert.That(character.Experience,
            Is.EqualTo(int.MaxValue));
    }

    [Test]
    public void Load_ReadsCharacterFile()
    {
        var character = Character.Load("character.txt");

        Assert.That(character.Name, Is.EqualTo("Aria"));
        Assert.That(character.CharacterClass, Is.EqualTo("Mage"));
        Assert.That(character.MaxHealth, Is.EqualTo(100));
        Assert.That(character.Level, Is.EqualTo(1));
        Assert.That(character.Experience, Is.EqualTo(0));
        Assert.That(character.Gold, Is.EqualTo(50));
        Assert.That(character.Strength, Is.EqualTo(12));
        Assert.That(character.Defense, Is.EqualTo(5));
    }

    [TestCase("Aria|Mage|100")]
    [TestCase("Aria|Mage|abc|1|0|50|12|5")]
    public void Load_RejectsMalformedFile(string content)
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, content);

            Assert.Throws<FormatException>(
                () => Character.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Юнит-тесты дополнительного задания

    [Test]
    public void AddItem_AddsItemToInventory()
    {
        var character = new Character("Aria", 100);

        character.AddItem("Sword");

        Assert.That(character.Inventory,
            Does.Contain("Sword"));
    }

    [Test]
    public void AddItem_RejectsDuplicate()
    {
        var character = new Character("Aria", 100);

        character.AddItem("Sword");

        Assert.Throws<InvalidOperationException>(
            () => character.AddItem("Sword"));

        Assert.That(character.Inventory.Count, Is.EqualTo(1));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void AddItem_RejectsEmptyName(string item)
    {
        var character = new Character("Aria", 100);

        Assert.Throws<InvalidOperationException>(
            () => character.AddItem(item));

        Assert.That(character.Inventory, Is.Empty);
    }

    [Test]
    public void RemoveItem_RemovesExistingItem()
    {
        var character = new Character("Aria", 100);

        character.AddItem("Sword");
        character.RemoveItem("Sword");

        Assert.That(character.Inventory, Is.Empty);
    }

    [Test]
    public void RemoveItem_RejectsMissingItem()
    {
        var character = new Character("Aria", 100);

        Assert.Throws<InvalidOperationException>(
            () => character.RemoveItem("Sword"));
    }

    [Test]
    public void Inventory_CannotBeChangedDirectly()
    {
        var character = new Character("Aria", 100);

        var inventory = (IList<string>)character.Inventory;

        Assert.Throws<NotSupportedException>(
            () => inventory.Add("Sword"));

        Assert.That(character.Inventory, Is.Empty);
    }
}
