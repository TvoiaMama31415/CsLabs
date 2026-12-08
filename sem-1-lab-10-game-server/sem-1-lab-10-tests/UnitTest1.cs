using NUnit.Framework;
using System.IO;
using System.Linq;

public class GameServerTests
{
    [Test]
    public void FindByLogin_ReturnsExpectedPlayer()
    {
        Server server = new Server();

        string[] lines = File.ReadAllLines("players.csv");

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            Player player = new Player(
                parts[0],
                Convert.ToInt32(parts[1]),
                Convert.ToInt32(parts[2]),
                Convert.ToBoolean(parts[3]));

            server.AddPlayer(player);
        }

        Assert.That(server.FindByDictionary("PixelMage"), Is.True);

        Player foundPlayer = server.Players.First(
            player => player.Login == "PixelMage");

        Assert.That(foundPlayer.Level, Is.EqualTo(12));
    }
}