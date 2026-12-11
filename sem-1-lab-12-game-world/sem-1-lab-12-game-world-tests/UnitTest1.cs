using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using GameReplay;

namespace sem_1_lab_12_game_world_tests;

public class Tests
{
    private string _tempDirectory = null!;
    private string _worldPath = null!;
    private string _scenarioPath = null!;
    private string _logPath = null!;

    [SetUp]
    public void Setup()
    {
        _tempDirectory = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(_tempDirectory);

        _worldPath = Path.Combine(_tempDirectory, "world.txt");
        _scenarioPath = Path.Combine(_tempDirectory, "interactions.txt");
        _logPath = Path.Combine(_tempDirectory, "game.log");

        File.WriteAllLines(_worldPath, new[]
        {
            "12|7",
            "############",
            "#....M...M.#",
            "#..P.......#",
            "#......C...#",
            "#....F.....#",
            "#.F......C.#",
            "############"
        });

        File.WriteAllLines(_scenarioPath, new[]
        {
            "5|4",
            "5|1",
            "5|4",
            "9|1",
            "7|3",
            "0|1",
            "5|1",
            "2|5",
            "5|4",
            "7|3",
            "9|5",
            "2|2",
            "9|1",
            "5|1",
            "2|5",
            "12|2",
            "9|5",
            "5|4"
        });
    }

    [TearDown]
    public void Cleanup()
    {
        Directory.Delete(_tempDirectory, true);
    }

    // Проверка игрока

    [Test]
    public void Player_InitialHealth_Is30()
    {
        Player player = new Player();

        Assert.That(player.Health, Is.EqualTo(30));
    }

    [TestCase(10, 20)]
    [TestCase(30, 0)]
    [TestCase(100, 0)]
    [TestCase(0, 30)]
    public void Player_TakeDamage(int damage, int expectedHealth)
    {
        Player player = new Player();

        player.TakeDamage(damage);

        Assert.That(player.Health, Is.EqualTo(expectedHealth));
    }

    [TestCase(5, 25)]
    [TestCase(10, 30)]
    [TestCase(100, 30)]
    public void Player_Heal(int amount, int expectedHealth)
    {
        Player player = new Player();
        player.TakeDamage(10);

        player.Heal(amount);

        Assert.That(player.Health, Is.EqualTo(expectedHealth));
    }

    [Test]
    public void Player_NegativeDamage_ThrowsException()
    {
        Player player = new Player();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => player.TakeDamage(-5));
    }

    [Test]
    public void Player_NegativeHealing_ThrowsException()
    {
        Player player = new Player();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => player.Heal(-5));
    }

    // Проверка игровых объектов

    [Test]
    public void Monster_Interact_DecreasesHealth()
    {
        Player player = new Player();
        GameObject monster = new Monster(5, 1);

        monster.Interact(player);

        Assert.That(player.Health, Is.EqualTo(20));
        Assert.That(monster.MapSymbol, Is.EqualTo('M'));
        Assert.That(monster.X, Is.EqualTo(5));
        Assert.That(monster.Y, Is.EqualTo(1));
    }

    [Test]
    public void Campfire_Interact_RestoresHealth()
    {
        Player player = new Player();
        GameObject campfire = new Campfire(5, 4);

        player.TakeDamage(10);
        campfire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(25));
        Assert.That(campfire.MapSymbol, Is.EqualTo('F'));
    }

    [Test]
    public void Campfire_HealFromZero()
    {
        Player player = new Player();
        GameObject campfire = new Campfire(5, 4);

        player.TakeDamage(30);
        campfire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(5));
    }

    [Test]
    public void Chest_FirstAndRepeatedInteraction()
    {
        Player player = new Player();
        GameObject chest = new Chest(7, 3);

        Assert.That(chest.MapSymbol, Is.EqualTo('C'));

        string firstResult = chest.Interact(player);

        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(firstResult, Is.EqualTo("Сундук открыт."));

        string secondResult = chest.Interact(player);

        Assert.That(secondResult, Is.EqualTo("Сундук уже открыт."));
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Chests_HaveIndependentStates()
    {
        Player player = new Player();

        Chest first = new Chest(7, 3);
        Chest second = new Chest(9, 5);

        first.Interact(player);

        Assert.That(first.MapSymbol, Is.EqualTo('c'));
        Assert.That(second.MapSymbol, Is.EqualTo('C'));
    }

    // Проверка игрового мира

    [Test]
    public void World_Load_CreatesObjects()
    {
        World world = World.Load(_worldPath);

        Assert.That(world.Player.Health, Is.EqualTo(30));
        Assert.That(world.FindAt(5, 1), Is.TypeOf<Monster>());
        Assert.That(world.FindAt(5, 4), Is.TypeOf<Campfire>());
        Assert.That(world.FindAt(7, 3), Is.TypeOf<Chest>());
    }

    [TestCase(0, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 2)]
    [TestCase(-1, 0)]
    [TestCase(0, -1)]
    [TestCase(12, 2)]
    [TestCase(0, 7)]
    public void World_FindAt_NoObject_ReturnsNull(int x, int y)
    {
        World world = World.Load(_worldPath);

        Assert.That(world.FindAt(x, y), Is.Null);
    }

    [Test]
    public void World_MapUpdatesAfterOpeningChest()
    {
        World world = World.Load(_worldPath);

        world.FindAt(7, 3)!.Interact(world.Player);

        string[] rows = world.GetMapRows();

        Assert.That(rows[3][7], Is.EqualTo('c'));
        Assert.That(rows[5][9], Is.EqualTo('C'));
    }

    // Проверка журнала

    [Test]
    public void GameLog_AppendGameEvent_CreatesCorrectRecord()
    {
        StringBuilder log = new StringBuilder();

        log.AppendGameEvent(
            1, new ReplayCell(7, 3), "Сундук открыт.");

        Assert.That(log.ToString(), Is.EqualTo(
            "Ход 1 | (7, 3) | Сундук открыт." +
            Environment.NewLine));
    }

    // Проверка игрового сеанса

    [Test]
    public void GameSession_InitialFrame()
    {
        GameSession session = new GameSession(
            _worldPath, _scenarioPath, _logPath);

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.CompletedSteps, Is.EqualTo(0));
        Assert.That(frame.TotalSteps, Is.EqualTo(18));
        Assert.That(frame.LastTarget, Is.Null);
        Assert.That(frame.LogText, Is.Empty);
        Assert.That(frame.MapRows.Count, Is.EqualTo(7));
    }

    [Test]
    public void GameSession_Step_ExecutesOneAction()
    {
        GameSession session = new GameSession(
            _worldPath, _scenarioPath, _logPath);

        session.Step();
        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(2));
        Assert.That(frame.Health, Is.EqualTo(20));
        Assert.That(frame.LastTarget, Is.EqualTo(
            new ReplayCell(5, 1)));

        Assert.That(frame.LogText, Does.Contain("Ход 1"));
        Assert.That(frame.LogText, Does.Contain("Ход 2"));
        Assert.That(File.Exists(_logPath), Is.False);
    }

    [Test]
    public void GameSession_GetFrame_DoesNotChangeState()
    {
        GameSession session = new GameSession(
            _worldPath, _scenarioPath, _logPath);

        session.Step();

        ReplayFrame first = session.GetFrame();
        ReplayFrame second = session.GetFrame();

        Assert.That(second.Health, Is.EqualTo(first.Health));
        Assert.That(second.CompletedSteps,
            Is.EqualTo(first.CompletedSteps));
        Assert.That(second.LogText, Is.EqualTo(first.LogText));
        Assert.That(second.LastTarget,
            Is.EqualTo(first.LastTarget));
        Assert.That(second.MapRows, Is.EqualTo(first.MapRows));
    }

    [Test]
    public void GameSession_InvalidTarget_ContinuesScenario()
    {
        GameSession session = new GameSession(
            _worldPath, _scenarioPath, _logPath);

        for (int i = 0; i < 16; i++)
        {
            session.Step();
        }

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(16));
        Assert.That(frame.LastTarget, Is.EqualTo(
            new ReplayCell(12, 2)));

        Assert.That(frame.LogText, Does.Contain(
            "Ход 16 | (12, 2) | Объект для взаимодействия отсутствует."));
    }

    [Test]
    public void GameSession_FullScenario_SavesLog()
    {
        GameSession session = new GameSession(
            _worldPath, _scenarioPath, _logPath);

        for (int i = 0; i < 18; i++)
        {
            session.Step();
        }

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(18));
        Assert.That(frame.Health, Is.EqualTo(10));
        Assert.That(frame.MapRows[3][7], Is.EqualTo('c'));
        Assert.That(frame.MapRows[5][9], Is.EqualTo('c'));
        Assert.That(File.Exists(_logPath), Is.True);

        string savedLog = File.ReadAllText(_logPath);

        Assert.That(savedLog, Is.EqualTo(frame.LogText));
        Assert.That(savedLog, Does.Contain(
            "Итоговое здоровье: 10."));
    }

    [Test]
    public void GameSession_StepAfterCompletion_ChangesNothing()
    {
        GameSession session = new GameSession(
            _worldPath, _scenarioPath, _logPath);

        for (int i = 0; i < 18; i++)
        {
            session.Step();
        }

        ReplayFrame before = session.GetFrame();

        session.Step();

        ReplayFrame after = session.GetFrame();

        Assert.That(after.CompletedSteps, Is.EqualTo(18));
        Assert.That(after.Health, Is.EqualTo(before.Health));
        Assert.That(after.LogText, Is.EqualTo(before.LogText));
        Assert.That(after.LastTarget, Is.EqualTo(before.LastTarget));
        Assert.That(after.MapRows, Is.EqualTo(before.MapRows));
    }
}