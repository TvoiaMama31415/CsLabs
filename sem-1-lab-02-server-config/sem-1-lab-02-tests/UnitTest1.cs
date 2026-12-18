
using NUnit.Framework;

[TestFixture]
public class ExampleTests
{
    [Test]
    public void ValidConfig_ServerIsReady()
    {
        string result = Program.CheckConfig(
            25565, 8, 20, 20, true, false, true);

        Assert.That(result,
            Is.EqualTo("Сервер готов к запуску."));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(65536)]
    public void InvalidPort_ServerCannotStart(int port)
    {
        string result = Program.CheckConfig(
            port, 8, 20, 20, true, false, true);

        Assert.That(result,
            Does.Contain("Запуск сервера невозможен."));

        Assert.That(result,
            Does.Contain("Порт должен находиться"));
    }

    [TestCase(1024)]
    [TestCase(65535)]
    public void ValidPort_ServerIsReady(int port)
    {
        string result = Program.CheckConfig(
            port, 8, 20, 20, true, false, true);

        Assert.That(result,
            Is.EqualTo("Сервер готов к запуску."));
    }

    [TestCase(1)]
    [TestCase(1023)]
    public void LowPort_ReturnsWarning(int port)
    {
        string result = Program.CheckConfig(
            port, 8, 20, 20, true, false, true);

        Assert.That(result,
            Does.Contain("дополнительные права"));
    }

    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(1)]
    public void InsufficientMemory_ServerCannotStart(int ram)
    {
        string result = Program.CheckConfig(
            25565, ram, 1, 20, true, false, true);

        Assert.That(result,
            Does.Contain("Запуск сервера невозможен."));

        Assert.That(result,
            Does.Contain("минимум 2 ГБ"));
    }

    [TestCase(2)]
    [TestCase(3)]
    public void LowMemory_ReturnsWarning(int ram)
    {
        string result = Program.CheckConfig(
            25565, ram, 10, 20, true, false, true);

        Assert.That(result,
            Does.Contain("не менее 4 ГБ"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void InvalidPlayers_ServerCannotStart(int players)
    {
        string result = Program.CheckConfig(
            25565, 8, players, 20, true, false, true);

        Assert.That(result,
            Does.Contain("Количество игроков должно быть положительным."));
    }

    [Test]
    public void TooManyPlayers_ServerCannotStart()
    {
        string result = Program.CheckConfig(
            25565, 4, 81, 20, true, false, true);

        Assert.That(result,
            Does.Contain("Запуск сервера невозможен."));

        Assert.That(result,
            Does.Contain("Недостаточно оперативной памяти"));
    }

    [TestCase(41)]
    [TestCase(80)]
    public void HighLoad_ReturnsWarning(int players)
    {
        string result = Program.CheckConfig(
            25565, 4, players, 20, true, false, true);

        Assert.That(result,
            Does.Contain("возможны задержки"));

        Assert.That(result,
            Does.Not.Contain("Запуск сервера невозможен."));
    }

    [Test]
    public void NormalLoad_ServerIsReady()
    {
        string result = Program.CheckConfig(
            25565, 4, 40, 20, true, false, true);

        Assert.That(result,
            Is.EqualTo("Сервер готов к запуску."));
    }

    [TestCase(0)]
    [TestCase(4)]
    public void InsufficientDiskSpace_ServerCannotStart(int diskSpace)
    {
        string result = Program.CheckConfig(
            25565, 8, 20, diskSpace, true, false, true);

        Assert.That(result,
            Does.Contain("Запуск сервера невозможен."));

        Assert.That(result,
            Does.Contain("минимум 5 ГБ"));
    }

    [TestCase(5)]
    [TestCase(9)]
    public void LowDiskSpace_ReturnsWarning(int diskSpace)
    {
        string result = Program.CheckConfig(
            25565, 8, 20, diskSpace, true, false, true);

        Assert.That(result,
            Does.Contain("На диске может не хватить места"));
    }

    [Test]
    public void ConflictingGameModes_ServerCannotStart()
    {
        string result = Program.CheckConfig(
            25565, 8, 20, 20, true, true, true);

        Assert.That(result,
            Does.Contain("Запуск сервера невозможен."));

        Assert.That(result,
            Does.Contain("Нельзя одновременно включить PvP и мирный режим."));
    }

    [Test]
    public void DisabledBackup_ReturnsWarning()
    {
        string result = Program.CheckConfig(
            25565, 8, 20, 20, true, false, false);

        Assert.That(result,
            Does.Contain("Сервер можно запустить"));

        Assert.That(result,
            Does.Contain("Резервное копирование отключено."));
    }

    [Test]
    public void MultipleErrors_ReturnsAllErrors()
    {
        string result = Program.CheckConfig(
            70000, 1, 0, 2, true, true, true);

        Assert.Multiple(() =>
        {
            Assert.That(result,
                Does.Contain("Запуск сервера невозможен."));

            Assert.That(result,
                Does.Contain("Порт должен находиться"));

            Assert.That(result,
                Does.Contain("минимум 2 ГБ"));

            Assert.That(result,
                Does.Contain("Количество игроков должно быть положительным."));

            Assert.That(result,
                Does.Contain("минимум 5 ГБ"));

            Assert.That(result,
                Does.Contain("Нельзя одновременно включить PvP и мирный режим."));
        });
    }

    [Test]
    public void MultipleWarnings_ReturnsAllWarnings()
    {
        string result = Program.CheckConfig(
            80, 3, 40, 7, true, false, false);

        Assert.Multiple(() =>
        {
            Assert.That(result,
                Does.Contain("Сервер можно запустить"));

            Assert.That(result,
                Does.Contain("дополнительные права"));

            Assert.That(result,
                Does.Contain("не менее 4 ГБ"));

            Assert.That(result,
                Does.Contain("возможны задержки"));

            Assert.That(result,
                Does.Contain("На диске может не хватить места"));

            Assert.That(result,
                Does.Contain("Резервное копирование отключено."));
        });
    }

    [Test]
    public void ErrorsAndWarnings_ReturnsBoth()
    {
        string result = Program.CheckConfig(
            70000, 8, 20, 20, true, false, false);

        Assert.Multiple(() =>
        {
            Assert.That(result,
                Does.Contain("Запуск сервера невозможен."));

            Assert.That(result,
                Does.Contain("Обнаруженные ошибки:"));

            Assert.That(result,
                Does.Contain("Предупреждения:"));

            Assert.That(result,
                Does.Contain("Порт должен находиться"));

            Assert.That(result,
                Does.Contain("Резервное копирование отключено."));
        });
    }

    [Test]
    public void MaxIntValues_NoOverflow()
    {
        string result = Program.CheckConfig(
            25565, int.MaxValue, int.MaxValue,
            int.MaxValue, true, false, true);

        Assert.That(result,
            Is.EqualTo("Сервер готов к запуску."));
    }
}
