using System;
using System.Text;

internal class Program
{
    private const int HistoryCapacity = 300 * ChartBuilder.Columns;

    private static readonly int[] ScaleSeconds = { 1, 10, 60, 300 };
    private static readonly string[] ScaleNames = { "1 сек", "10 сек", "1 мин", "5 мин" };

    private static readonly MetricHistory CpuHistory = new MetricHistory(HistoryCapacity);
    private static readonly MetricHistory RamHistory = new MetricHistory(HistoryCapacity);
    private static readonly MetricHistory TempHistory = new MetricHistory(HistoryCapacity);

    private static readonly object Sync = new object();
    private static int scaleIndex = 0;
    private static double lastCpu, lastRam, lastTemp;

    private static void Main()
    {
        var monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        monitor.Start();

        lock (Sync)
        {
            Draw();
        }
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (key.KeyChar >= '1' && key.KeyChar <= '4')
            {
                lock (Sync)
                {
                    scaleIndex = key.KeyChar - '1';
                    Draw();
                }
            }
        }

        monitor.Stop();
        Console.WriteLine("Мониторинг остановлен.");
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        lock (Sync)
        {
            lastCpu = cpu;
            lastRam = ram;
            lastTemp = temperature;

            CpuHistory.Add(cpu);
            RamHistory.Add(ram);
            TempHistory.Add(temperature);

            Draw();
        }
    }

    private static void Draw()
    {
        Console.Clear();
        Console.WriteLine($"Масштаб: {ScaleNames[scaleIndex]} на колонку");
        Console.WriteLine("Клавиши: 1 - 1 сек, 2 - 10 сек, 3 - 1 мин, 4 - 5 мин, Enter - выход");
        Console.WriteLine();

        PrintMetric("CPU", "%", lastCpu, CpuHistory);
        PrintMetric("RAM", "%", lastRam, RamHistory);
        PrintMetric("Температура", " °C", lastTemp, TempHistory);
    }

    private static void PrintMetric(string title, string unit, double current, MetricHistory history)
    {
        Console.WriteLine($"{title}: {current}{unit}");

        int[] columns = ChartBuilder.BuildColumns(history.Data, history.Count, ScaleSeconds[scaleIndex]);
        Console.WriteLine(ChartBuilder.RenderChart(columns));
        Console.WriteLine();
    }
}

public class MetricHistory
{
    public int[] Data { get; }
    public int Count { get; private set; }

    public MetricHistory(int capacity)
    {
        Data = new int[capacity];
    }

    public void Add(double value)
    {
        int rounded = (int)Math.Round(value, MidpointRounding.AwayFromZero);

        if (Count < Data.Length)
        {
            Data[Count] = rounded;
            Count++;
        }
        else
        {
            Array.Copy(Data, 1, Data, 0, Data.Length - 1);
            Data[Data.Length - 1] = rounded;
        }
    }
}

public static class ChartBuilder
{
    public const int Columns = 20;
    public const int Height = 10;

    public static int[] BuildColumns(int[] history, int count, int secondsPerColumn)
    {
        int[] columns = new int[Columns];

        for (int c = 0; c < Columns; c++)
        {
            int columnsFromRight = Columns - 1 - c;
            int end = count - columnsFromRight * secondsPerColumn;
            int start = end - secondsPerColumn;

            if (start < 0)
            {
                start = 0;
            }

            if (end <= start)
            {
                columns[c] = -1;
                continue;
            }

            int sum = 0;
            for (int i = start; i < end; i++)
            {
                sum += history[i];
            }

            columns[c] = (int)Math.Round((double)sum / (end - start), MidpointRounding.AwayFromZero);
        }

        return columns;
    }

    public static string RenderChart(int[] columns)
    {
        var sb = new StringBuilder();

        for (int row = 0; row < Height; row++)
        {
            int level = Height - row;
            int threshold = (level - 1) * 10; 

            sb.Append($"{level * 10,3}% |");

            for (int c = 0; c < columns.Length; c++)
            {
                int value = columns[c];

                if (value < 0)
                {
                    sb.Append(' ');
                }
                else if (value > threshold)
                {
                    sb.Append('#');
                }
                else
                {
                    sb.Append('.');
                }
            }

            sb.AppendLine();
        }

        sb.Append("     +");
        sb.Append(new string('-', columns.Length));

        return sb.ToString();
    }
}