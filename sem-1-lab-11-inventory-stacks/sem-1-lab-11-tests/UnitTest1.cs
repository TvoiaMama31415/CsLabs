using System;
using System.Linq;
using NUnit.Framework;

public class ItemStackTests
{
    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        var result = stack.Split(3);

        Assert.That(result.Select(x => x.Count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void CreateStack_ReturnsCorrectProperties()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.That(stack.Item, Is.EqualTo("Камень"));
        Assert.That(stack.Count, Is.EqualTo(25));
    }

    [Test]
    public void MergeStacks_ReturnsCorrectCount()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 40);

        ItemStack result = first + second;

        Assert.That(result.Count, Is.EqualTo(65));
        Assert.That(result.Item, Is.EqualTo("Камень"));
    }

    [Test]
    public void SubtractItems_ReturnsCorrectCount()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        ItemStack result = stack - 10;

        Assert.That(result.Count, Is.EqualTo(15));
    }

    [Test]
    public void EqualStacks_ReturnsTrue()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 25);

        Assert.That(first == second, Is.True);
    }

    [Test]
    public void DifferentStacks_ReturnsTrueForNotEqual()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 25);

        Assert.That(first != second, Is.True);
    }

    [Test]
    public void CompareWithNull_ReturnsFalse()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack? second = null;

        Assert.That(first == second, Is.False);
    }

    [Test]
    public void MergeDifferentItems_ThrowsException()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 40);

        Assert.Throws<InvalidOperationException>(() =>
        {
            ItemStack result = first + second;
        });
    }

    [Test]
    public void SplitIntoTooManyParts_ThrowsException()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        Assert.Throws<InvalidOperationException>(() =>
        {
            stack.Split(15);
        });
    }

    [Test]
    public void NegativeCount_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            new ItemStack("Камень", -10);
        });
    }

    [Test]
    public void ToString_ReturnsCorrectText()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.That(stack.ToString(),
            Is.EqualTo("Камень x25"));
    }
    [Test]
    public void MergeOverflow_ReturnsTwoStacks()
    {
        ItemStack first = new ItemStack("Камень", 700);
        ItemStack second = new ItemStack("Камень", 500);

        var result = (first + second).SplitWithOverflow();

        Assert.That(result.Select(x => x.Count),
            Is.EqualTo(new[] { 999, 201 }));
    }

    [Test]
    public void TorchOverflow_ReturnsCorrectStacks()
    {
        ItemStack stack = new ItemStack("Факел", 250);

        var result = stack.SplitWithOverflow();

        Assert.That(result.Select(x => x.Count),
            Is.EqualTo(new[] { 99, 99, 52 }));
    }

    [Test]
    public void StackAtLimit_RemainsUnchanged()
    {
        ItemStack stack = new ItemStack("Камень", 999);

        var result = stack.SplitWithOverflow();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].Count, Is.EqualTo(999));
    }

    [Test]
    public void MergeIntegerOverflow_ThrowsException()
    {
        ItemStack first = new ItemStack("Камень", int.MaxValue);
        ItemStack second = new ItemStack("Камень", 1);

        Assert.Throws<InvalidOperationException>(() =>
        {
            ItemStack result = first + second;
        });
    }

    [Test]
    public void Inventory_MergePreservesItems()
    {
        Inventory inventory = new Inventory();

        inventory.AddStack(new ItemStack("Камень", 700));
        inventory.AddStack(new ItemStack("Камень", 500));

        Assert.That(inventory.MergeStacks(1, 2), Is.True);

        Assert.That(
            inventory.FindStackForNumber(1).Count,
            Is.EqualTo(999));

        Assert.That(
            inventory.FindStackForNumber(2).Count,
            Is.EqualTo(201));
    }

    [Test]
    public void Inventory_CannotMergeStackWithItself()
    {
        Inventory inventory = new Inventory();

        inventory.AddStack(new ItemStack("Камень", 50));

        Assert.That(inventory.MergeStacks(1, 1), Is.False);

        Assert.That(
            inventory.FindStackForNumber(1).Count,
            Is.EqualTo(50));
    }
}