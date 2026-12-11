using System;
using NUnit.Framework;

public class MapTests
{
    [Test]
    public void Constructor_CreatesCorrectSize()
    {
        Map map = new Map(5, 3);

        Assert.That(map.GetWidth(), Is.EqualTo(5));
        Assert.That(map.GetHeight(), Is.EqualTo(3));
    }

    [Test]
    public void Constructor_CreatesEmptyMap()
    {
        Map map = new Map(5, 3);

        Assert.That(map.ShowMap(),
            Is.EqualTo("P....\n.....\n.....\n"));
    }

    [TestCase(0, 5)]
    [TestCase(5, 0)]
    [TestCase(-1, 5)]
    [TestCase(5, -1)]
    public void Constructor_RejectsInvalidSize(int width, int height)
    {
        Assert.Throws<ArgumentException>(() =>
        {
            new Map(width, height);
        });
    }

    [TestCase(1, '.')]
    [TestCase(2, '#')]
    [TestCase(3, 'W')]
    [TestCase(4, '^')]
    public void ChangeCell_ChangesType(int type, char expected)
    {
        Map map = new Map(5, 3);

        map.ChangeCell(2, 1, 4);
        map.ChangeCell(2, 1, 2);
        map.ChangeCell(2, 1, type);

        string[] rows = map.ShowMap().Split('\n');

        Assert.That(rows[1][2], Is.EqualTo(expected));
    }

    [Test]
    public void PlayerCell_MovesPlayer()
    {
        Map map = new Map(5, 3);

        map.PlayerCell(2, 1);

        Assert.That(map.ShowMap(),
            Is.EqualTo(".....\n..P..\n.....\n"));
    }

    [Test]
    public void PlayerCell_PreservesCellType()
    {
        Map map = new Map(5, 3);

        map.ChangeCell(2, 1, 3);
        map.PlayerCell(2, 1);
        map.PlayerCell(4, 2);

        string[] rows = map.ShowMap().Split('\n');

        Assert.That(rows[1][2], Is.EqualTo('W'));
        Assert.That(rows[2][4], Is.EqualTo('P'));
    }

    [TestCase(-1, 0)]
    [TestCase(0, -1)]
    [TestCase(5, 0)]
    [TestCase(0, 3)]
    public void ChangeCell_RejectsInvalidPosition(int x, int y)
    {
        Map map = new Map(5, 3);
        string original = map.ShowMap();

        Assert.Throws<ArgumentException>(() =>
        {
            map.ChangeCell(x, y, 2);
        });

        Assert.That(map.ShowMap(), Is.EqualTo(original));
    }

    [TestCase(-1, 0)]
    [TestCase(0, -1)]
    [TestCase(5, 0)]
    [TestCase(0, 3)]
    public void PlayerCell_RejectsInvalidPosition(int x, int y)
    {
        Map map = new Map(5, 3);
        string original = map.ShowMap();

        Assert.Throws<ArgumentException>(() =>
        {
            map.PlayerCell(x, y);
        });

        Assert.That(map.ShowMap(), Is.EqualTo(original));
    }

    [Test]
    public void Recovery_ReturnsFalseWithoutSnapshot()
    {
        Map map = new Map(5, 3);

        Assert.That(map.Recovery(), Is.False);
    }

    [Test]
    public void Recovery_RestoresCells()
    {
        Map map = new Map(5, 3);

        map.ChangeCell(2, 1, 3);

        string original = map.ShowMap();

        map.Snapshot();
        map.ChangeCell(2, 1, 4);

        Assert.That(map.Recovery(), Is.True);
        Assert.That(map.ShowMap(), Is.EqualTo(original));
    }

    [Test]
    public void Recovery_RestoresPlayerPosition()
    {
        Map map = new Map(5, 3);

        map.PlayerCell(2, 1);

        string original = map.ShowMap();

        map.Snapshot();
        map.PlayerCell(4, 2);

        Assert.That(map.Recovery(), Is.True);
        Assert.That(map.ShowMap(), Is.EqualTo(original));
    }

    [Test]
    public void Snapshot_IsIndependent()
    {
        Map map = new Map(5, 3);

        string original = map.ShowMap();

        map.Snapshot();

        map.ChangeCell(1, 1, 2);
        map.PlayerCell(3, 2);

        Assert.That(map.Recovery(), Is.True);
        Assert.That(map.ShowMap(), Is.EqualTo(original));

        map.ChangeCell(2, 2, 4);
        map.PlayerCell(4, 1);

        Assert.That(map.Recovery(), Is.True);
        Assert.That(map.ShowMap(), Is.EqualTo(original));
    }

    [Test]
    public void Snapshot_ReplacesPreviousSnapshot()
    {
        Map map = new Map(5, 3);

        map.Snapshot();

        map.ChangeCell(2, 1, 3);
        map.PlayerCell(3, 2);

        string secondState = map.ShowMap();

        map.Snapshot();

        map.ChangeCell(2, 1, 4);
        map.PlayerCell(1, 1);

        Assert.That(map.Recovery(), Is.True);
        Assert.That(map.ShowMap(), Is.EqualTo(secondState));
    }
}