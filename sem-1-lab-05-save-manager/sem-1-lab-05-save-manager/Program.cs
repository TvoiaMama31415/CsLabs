
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace sem_1_lab_05_save_manager
{
    public class Position
    {
        [JsonProperty("x", Required = Required.Always)]
        public int X { get; set; }

        [JsonProperty("y", Required = Required.Always)]
        public int Y { get; set; }
    }

    public class SaveData
    {
        [JsonProperty("character", Required = Required.Always)]
        public string Character { get; set; } = "";

        [JsonProperty("map", Required = Required.Always)]
        public string Map { get; set; } = "";

        [JsonProperty("position", Required = Required.Always)]
        public Position Position { get; set; } = new Position();

        [JsonProperty("health", Required = Required.Always)]
        public int Health { get; set; }

        [JsonProperty("inventory", Required = Required.Always)]
        public List<string> Inventory { get; set; } = new List<string>();
    }

    public class SaveEntry
    {
        [JsonProperty("name", Required = Required.Always)]
        public string Name { get; set; } = "";

        [JsonProperty("file", Required = Required.Always)]
        public string FileName { get; set; } = "";

        [JsonProperty("updatedAt", Required = Required.Always)]
        public DateTime UpdatedAt { get; set; }
    }

    public static class Program
    {
        private const string IndexPath = "index.json";
        private const string SavesDir = "saves";
        private const string BackupsDir = "backups";
        private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

        private static void Main()
        {
            try
            {
                Directory.CreateDirectory(SavesDir);
                Directory.CreateDirectory(BackupsDir);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Не удалось создать каталоги: {ex.Message}");
                return;
            }

            List<SaveEntry>? entries = LoadIndex(IndexPath);

            if (entries is null)
            {
                return;
            }

            while (true)
            {
                PrintMenu();
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            PrintIndex(entries);
                            break;

                        case "2":
                        case "3":
                        case "4":
                        case "5":
                        case "6":
                            ExecuteSaveCommand(choice, entries);
                            break;

                        case "7":
                        case null:
                            return;

                        default:
                            Console.WriteLine("Неверный выбор.");
                            break;
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
                {
                    Console.WriteLine($"Не удалось выполнить операцию: {ex.Message}");
                }
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("""

                ==== МЕНЮ ====
                1. Показать список сохранений
                2. Посмотреть данные сохранения
                3. Изменить данные персонажа
                4. Создать резервную копию
                5. Восстановить резервную копию
                6. Удалить сохранение
                7. Выйти
                """);

            Console.Write("Выберите действие: ");
        }

        private static void PrintIndex(List<SaveEntry> entries)
        {
            Console.WriteLine($"Сохранений: {entries.Count}");

            foreach (SaveEntry entry in entries)
            {
                Console.WriteLine(
                    $"- {entry.Name} ({entry.FileName}), {entry.UpdatedAt.ToString(DateFormat)}");
            }
        }

        private static void ExecuteSaveCommand(
            string choice, List<SaveEntry> entries)
        {
            SaveEntry? entry = SelectSave(entries);

            if (entry is null)
            {
                return;
            }

            switch (choice)
            {
                case "2":
                    ViewSave(entry);
                    break;

                case "3":
                    EditSave(SavesDir, IndexPath, entries, entry);
                    break;

                case "4":
                    CreateBackup(SavesDir, BackupsDir, entry);
                    break;

                case "5":
                    RestoreBackup(SavesDir, BackupsDir, entry);
                    break;

                case "6":
                    DeleteSave(SavesDir, IndexPath, entries, entry);
                    break;
            }
        }

        private static SaveEntry? SelectSave(List<SaveEntry> entries)
        {
            Console.Write("Введите имя сохранения: ");

            string saveName = Console.ReadLine()?.Trim() ?? "";

            SaveEntry? entry = FindByName(entries, saveName);

            if (entry is null)
            {
                Console.WriteLine($"Сохранение '{saveName}' не найдено.");
            }

            return entry;
        }

        public static List<SaveEntry>? LoadIndex(string indexPath)
        {
            try
            {
                string json = File.ReadAllText(indexPath);

                List<SaveEntry>? entries =
                    JsonConvert.DeserializeObject<List<SaveEntry>>(json);

                if (entries is null)
                {
                    Console.WriteLine(
                        $"Индекс {indexPath} не содержит списка сохранений.");

                    return null;
                }

                foreach (SaveEntry entry in entries)
                {
                    if (entry is null ||
                        string.IsNullOrWhiteSpace(entry.Name) ||
                        string.IsNullOrWhiteSpace(entry.FileName) ||
                        entry.FileName != Path.GetFileName(entry.FileName) ||
                        entry.FileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                        entry.FileName == "." ||
                        entry.FileName == "..")
                    {
                        Console.WriteLine(
                            $"Индекс {indexPath} содержит некорректную запись.");

                        return null;
                    }
                }

                return entries;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                Console.WriteLine(
                    $"Не удалось прочитать индекс {indexPath}: {ex.Message}");

                return null;
            }
        }

        public static SaveData? LoadSave(
            string savesDirectory, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.FileName);

            try
            {
                string json = File.ReadAllText(path);

                SaveData? save =
                    JsonConvert.DeserializeObject<SaveData>(json);

                if (save is null ||
                    save.Position is null ||
                    save.Inventory is null)
                {
                    Console.WriteLine(
                        $"Сохранение '{entry.Name}' ({path}) повреждено.");

                    return null;
                }

                return save;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                Console.WriteLine(
                    $"Не удалось прочитать сохранение '{entry.Name}' ({path}): {ex.Message}");

                return null;
            }
        }

        public static void PrintSave(SaveEntry entry, SaveData save)
        {
            Console.WriteLine($"Имя слота: {entry.Name}");
            Console.WriteLine($"Файл: {entry.FileName}");

            Console.WriteLine(
                $"Изменено: {entry.UpdatedAt.ToString(DateFormat)}");

            Console.WriteLine($"Персонаж: {save.Character}");
            Console.WriteLine($"Карта: {save.Map}");
            Console.WriteLine($"Позиция: X={save.Position.X}, Y={save.Position.Y}");
            Console.WriteLine($"Здоровье: {save.Health}");
            Console.WriteLine($"Инвентарь: {string.Join(", ", save.Inventory)}");
        }

        public static SaveEntry? FindByName(
            List<SaveEntry> entries, string name)
        {
            foreach (SaveEntry entry in entries)
            {
                if (string.Equals(
                    entry.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }

            return null;
        }

        private static void ViewSave(SaveEntry entry)
        {
            SaveData? save = LoadSave(SavesDir, entry);

            if (save is not null)
            {
                PrintSave(entry, save);
            }
        }

        public static void EditSave(
            string savesDirectory,
            string indexPath,
            List<SaveEntry> entries,
            SaveEntry entry)
        {
            SaveData? save = LoadSave(savesDirectory, entry);

            if (save is null)
            {
                return;
            }

            Console.WriteLine("Пустой ввод оставляет прежнее значение.");

            save.Character = ReadText("Персонаж", save.Character);
            save.Map = ReadText("Карта", save.Map);
            save.Position.X = ReadNumber("X", save.Position.X);
            save.Position.Y = ReadNumber("Y", save.Position.Y);
            save.Health = ReadNumber("Здоровье", save.Health);
            save.Inventory = ReadInventory(save.Inventory);

            SaveGame(savesDirectory, entry, save);

            entry.UpdatedAt = DateTime.Now;

            SaveIndex(indexPath, entries);

            Console.WriteLine("Сохранено.");
        }

        private static string ReadText(
            string label, string currentValue)
        {
            Console.Write($"{label} ({currentValue}): ");

            string? input = Console.ReadLine();

            return string.IsNullOrWhiteSpace(input)
                ? currentValue
                : input.Trim();
        }

        private static int ReadNumber(
            string label, int currentValue)
        {
            while (true)
            {
                Console.Write($"{label} ({currentValue}): ");

                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }

                if (int.TryParse(input, out int number))
                {
                    return number;
                }

                Console.WriteLine(
                    "Введите целое число или оставьте поле пустым.");
            }
        }

        private static List<string> ReadInventory(
            List<string> currentInventory)
        {
            Console.WriteLine(
                $"Текущий инвентарь: {string.Join(", ", currentInventory)}");

            Console.Write(
                "Введите предметы через запятую (Enter — оставить, - — очистить): ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return currentInventory;
            }

            if (input.Trim() == "-")
            {
                return new List<string>();
            }

            string[] items = input.Split(',',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            return items.Length == 0
                ? currentInventory
                : new List<string>(items);
        }

        public static void SaveGame(
            string savesDirectory,
            SaveEntry entry,
            SaveData save)
        {
            Directory.CreateDirectory(savesDirectory);

            string path = Path.Combine(savesDirectory, entry.FileName);

            string json = JsonConvert.SerializeObject(
                save, Formatting.Indented);

            File.WriteAllText(path, json);
        }

        public static void SaveIndex(
            string indexPath, List<SaveEntry> entries)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                DateFormatString = DateFormat
            };

            string json = JsonConvert.SerializeObject(
                entries, Formatting.Indented, settings);

            File.WriteAllText(indexPath, json);
        }

        public static void CreateBackup(
            string savesDirectory,
            string backupsDirectory,
            SaveEntry entry)
        {
            string source = Path.Combine(
                savesDirectory, entry.FileName);

            string destination = Path.Combine(
                backupsDirectory, entry.FileName);

            if (!File.Exists(source))
            {
                Console.WriteLine(
                    $"Файл сохранения не найден: {source}");

                return;
            }

            Directory.CreateDirectory(backupsDirectory);

            File.Copy(source, destination, overwrite: true);

            Console.WriteLine(
                $"Резервная копия создана: {destination}");
        }

        public static void RestoreBackup(
            string savesDirectory,
            string backupsDirectory,
            SaveEntry entry)
        {
            string source = Path.Combine(
                backupsDirectory, entry.FileName);

            string destination = Path.Combine(
                savesDirectory, entry.FileName);

            if (!File.Exists(source))
            {
                Console.WriteLine(
                    $"Резервная копия не найдена: {source}");

                return;
            }

            Directory.CreateDirectory(savesDirectory);

            File.Copy(source, destination, overwrite: true);

            Console.WriteLine(
                $"Сохранение восстановлено из: {source}");
        }

        public static void DeleteSave(
            string savesDirectory,
            string indexPath,
            List<SaveEntry> entries,
            SaveEntry entry)
        {
            string path = Path.Combine(
                savesDirectory, entry.FileName);

            if (File.Exists(path))
            {
                File.Delete(path);
            }
            else
            {
                Console.WriteLine($"Файл отсутствует: {path}");
            }

            entries.Remove(entry);

            SaveIndex(indexPath, entries);

            Console.WriteLine(
                $"Сохранение {entry.Name} удалено.");
        }
    }
}
