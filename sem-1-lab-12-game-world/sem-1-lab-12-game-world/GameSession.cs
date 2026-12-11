using System.Collections.Generic;
using System.IO;
using System.Text;
using GameReplay;

public static class GameLogExtensions
{
    public static void AppendGameEvent(
        this StringBuilder builder,
        int step,
        ReplayCell target,
        string result)
    {
        builder.AppendLine(
            $"Ход {step} | ({target.X}, {target.Y}) | {result}");
    }
}

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log = new StringBuilder();
    private readonly string _logPath;

    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession(
        string worldPath,
        string scenarioPath,
        string logPath = "game.log")
    {
        _world = World.Load(worldPath);
        _targets = LoadTargets(scenarioPath);
        _logPath = logPath;
    }

    private static List<ReplayCell> LoadTargets(string path)
    {
        List<ReplayCell> targets = new List<ReplayCell>();
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);

            targets.Add(new ReplayCell(x, y));
        }

        return targets;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _targets.Count,
            _lastTarget,
            _log.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_completedSteps];

        GameObject? gameObject = _world.FindAt(target.X, target.Y);

        string result = gameObject == null
            ? "Объект для взаимодействия отсутствует."
            : gameObject.Interact(_world.Player);

        _lastTarget = target;
        _completedSteps++;

        _log.AppendGameEvent(_completedSteps, target, result);

        if (_completedSteps == _targets.Count)
        {
            SaveLog();
        }
    }

    private void SaveLog()
    {
        _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");

        File.WriteAllText(_logPath, _log.ToString());
    }
}