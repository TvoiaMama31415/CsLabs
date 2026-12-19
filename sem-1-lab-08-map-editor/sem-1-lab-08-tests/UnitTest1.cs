
using System;
using System.IO;
using NUnit.Framework;

public class MapTests
{
    // Тест преподавателя
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        var map = Map.Load("map.txt");
        var snapshot = map.CreateSnapshot();

        map.MovePlayer(new Position(2, 2));
        map.Restore(snapshot);

        Assert.That(map.Player.Position,
            Is.EqualTo(snapshot.PlayerPosition));
    }

    [Test]
    public void NewMap_HasCorrectDimensions()
    {
        var map = new Map(3, 2);

        Assert.That(map.Width, Is.EqualTo(3));
        Assert.That(map.Height, Is.EqualTo(2));

        Assert.That(map.GetCell(new Position(2, 1)).Type,
            Is.EqualTo(CellType.Ground));
    }

    [Test]
    public void SetCell_ChangesCorrectCell()
    {
        var map = new Map(3, 2);

        map.SetCell(new Position(2, 1), CellType.Water);

        Assert.That(map.GetCell(new Position(2, 1)).Type,
            Is.EqualTo(CellType.Water));

        Assert.That(map.GetCell(new Position(1, 0)).Type,
            Is.EqualTo(CellType.Ground));
    }

    [Test]
    public void MovePlayer_ChangesPosition()
    {
        var map = new Map(5, 5);

        map.PlacePlayer(new Position(0, 0));
        map.MovePlayer(new Position(3, 2));

        Assert.That(map.Player.Position,
            Is.EqualTo(new Position(3, 2)));

        Assert.That(map.HasPlayer, Is.True);
    }

    [Test]
    public void Player_DoesNotChangeTerrain()
    {
        var map = new Map(3, 2);
        var p = new Position(1, 0);

        map.SetCell(p, CellType.Water);
        map.PlacePlayer(p);
        map.MovePlayer(new Position(2, 0));

        Assert.That(map.GetCell(p).Type,
            Is.EqualTo(CellType.Water));
    }

    [Test]
    public void Restore_ReturnsSavedCells()
    {
        var map = new Map(3, 2);
        var p = new Position(1, 1);

        map.SetCell(p, CellType.Wall);

        var snapshot = map.CreateSnapshot();

        map.SetCell(p, CellType.Lava);
        map.Restore(snapshot);

        Assert.That(map.GetCell(p).Type,
            Is.EqualTo(CellType.Wall));
    }

    [Test]
    public void Snapshot_CanBeRestoredMoreThanOnce()
    {
        var map = new Map(3, 2);
        var p = new Position(0, 0);

        var snapshot = map.CreateSnapshot();

        map.SetCell(p, CellType.Water);
        map.Restore(snapshot);

        map.SetCell(p, CellType.Lava);
        map.Restore(snapshot);

        Assert.That(map.GetCell(p).Type,
            Is.EqualTo(CellType.Ground));
    }

    // Проверка дополнительного задания
    [Test]
    public void Checkpoints_AreIndependent()
    {
        var map = new Map(3, 2);
        var p = new Position(1, 0);

        map.SetCell(p, CellType.Water);
        map.PlacePlayer(new Position(0, 0));

        map.SaveCheckpoint("First");

        map.SetCell(p, CellType.Lava);
        map.MovePlayer(new Position(2, 1));

        map.SaveCheckpoint("Second");

        map.RestoreCheckpoint("First");

        Assert.That(map.GetCell(p).Type,
            Is.EqualTo(CellType.Water));

        Assert.That(map.Player.Position,
            Is.EqualTo(new Position(0, 0)));

        map.SetCell(p, CellType.Wall);
        map.RestoreCheckpoint("Second");

        Assert.That(map.GetCell(p).Type,
            Is.EqualTo(CellType.Lava));

        Assert.That(map.Player.Position,
            Is.EqualTo(new Position(2, 1)));

        map.RestoreCheckpoint("First");

        Assert.That(map.GetCell(p).Type,
            Is.EqualTo(CellType.Water));
    }

    [Test]
    public void Restore_ReturnsMapSizeAndRemovedPlayer()
    {
        var map = new Map(3, 2);
        var snapshot = map.CreateSnapshot();

        var other = new Map(4, 4);

        other.PlacePlayer(new Position(3, 3));

        map.Restore(other.CreateSnapshot());
        map.Restore(snapshot);

        Assert.That(map.Width, Is.EqualTo(3));
        Assert.That(map.Height, Is.EqualTo(2));
        Assert.That(map.HasPlayer, Is.False);
    }

    [TestCase(0, 2)]
    [TestCase(3, 0)]
    [TestCase(-1, 2)]
    public void NewMap_InvalidSize_Throws(
        int width, int height)
    {
        Assert.Throws<ArgumentException>(
            () => new Map(width, height));
    }

    [TestCase(-1, 0)]
    [TestCase(3, 0)]
    [TestCase(0, 2)]
    public void InvalidCoordinates_Throw(int x, int y)
    {
        var map = new Map(3, 2);
        var p = new Position(x, y);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => map.GetCell(p));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => map.SetCell(p, CellType.Wall));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => map.MovePlayer(p));
    }

    [TestCase("3|2\n...\n..")]
    [TestCase("3|2\n...")]
    [TestCase("3|1\n....")]
    [TestCase("3|1\n.a.")]
    [TestCase("3|1\nP.P")]
    [TestCase("0|2\n\n")]
    public void Load_InvalidMap_Throws(string content)
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, content);

            Assert.Throws<FormatException>(
                () => Map.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void Load_ValidMap_ReadsCellsAndPlayer()
    {
        var map = Map.Load("map.txt");

        Assert.That(map.Width, Is.EqualTo(10));
        Assert.That(map.Height, Is.EqualTo(6));

        Assert.That(map.GetCell(new Position(3, 2)).Type,
            Is.EqualTo(CellType.Water));

        Assert.That(map.Player.Position,
            Is.EqualTo(new Position(5, 3)));
    }
}
