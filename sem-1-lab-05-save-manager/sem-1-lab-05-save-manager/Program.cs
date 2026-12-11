using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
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
            List<SaveEntry> entries;

            try
            {
                Directory.CreateDirectory(SavesDir);
                Directory.CreateDirectory(BackupsDir);
                entries = LoadIndex(IndexPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                Console.WriteLine($"Не удалось начать работу: {ex.Message}");
                return;
            }

            while (true)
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
                string? choice = Console.ReadLine();

                // Для команд 2–6 выбор сохранения выполняется одинаково.
                SaveEntry? entry = null;
                if (choice is "2" or "3" or "4" or "5" or "6")
                {
                    Console.Write("Введите имя сохранения: ");
                    string saveName = Console.ReadLine()?.Trim() ?? "";
                    entry = FindByName(entries, saveName);

                    if (entry is null)
                    {
                        Console.WriteLine($"Сохранение '{saveName}' не найдено.");
                        continue;
                    }
                }

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine(GetIndexInfo(entries));
                            break;

                        case "2":
                            {
                                SaveData save = LoadSave(SavesDir, entry!);
                                Console.WriteLine(GetSaveInfo(entry!, save));
                                break;
                            }

                        case "3":
                            {
                                SaveData save = LoadSave(SavesDir, entry!);
                                Console.WriteLine("Пустой ввод оставляет прежнее значение.");

                                Console.Write($"Персонаж ({save.Character}): ");
                                save.Character = GetUpdatedText(Console.ReadLine(), save.Character);

                                Console.Write($"Карта ({save.Map}): ");
                                save.Map = GetUpdatedText(Console.ReadLine(), save.Map);

                                Console.Write($"X ({save.Position.X}): ");
                                save.Position.X = GetUpdatedNumber(Console.ReadLine(), save.Position.X);

                                Console.Write($"Y ({save.Position.Y}): ");
                                save.Position.Y = GetUpdatedNumber(Console.ReadLine(), save.Position.Y);

                                Console.Write($"Здоровье ({save.Health}): ");
                                save.Health = GetUpdatedNumber(Console.ReadLine(), save.Health);

                                Console.WriteLine($"Текущий инвентарь: {string.Join(", ", save.Inventory)}");
                                Console.Write("Предметы через запятую (Enter — оставить, - — очистить): ");
                                save.Inventory = GetUpdatedInventory(Console.ReadLine(), save.Inventory);

                                EditSave(SavesDir, IndexPath, entries, entry!, save);
                                Console.WriteLine("Изменения сохранены.");
                                break;
                            }

                        case "4":
                            CreateBackup(SavesDir, BackupsDir, entry!);
                            Console.WriteLine("Резервная копия создана.");
                            break;

                        case "5":
                            RestoreBackup(SavesDir, BackupsDir, entry!);
                            entry!.UpdatedAt = DateTime.Now;
                            SaveIndex(IndexPath, entries);
                            Console.WriteLine("Сохранение восстановлено.");
                            break;

                        case "6":
                            DeleteSave(SavesDir, IndexPath, entries, entry!);
                            Console.WriteLine($"Сохранение '{entry!.Name}' удалено.");
                            break;

                        case "7":
                        case null:
                            return;

                        default:
                            Console.WriteLine("Неверный выбор.");
                            break;
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or FormatException or ArgumentException)
                {
                    Console.WriteLine($"Не удалось выполнить операцию: {ex.Message}");
                }
            }
        }

        public static List<SaveEntry> LoadIndex(string indexPath)
        {
            string json = File.ReadAllText(indexPath);
            List<SaveEntry>? entries = JsonConvert.DeserializeObject<List<SaveEntry>>(json);

            if (entries is null)
            {
                throw new JsonException("Индекс не содержит списка сохранений.");
            }

            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (SaveEntry entry in entries)
            {
                if (entry is null || string.IsNullOrWhiteSpace(entry.Name) ||
                    string.IsNullOrWhiteSpace(entry.FileName) ||
                    entry.FileName != Path.GetFileName(entry.FileName) ||
                    entry.FileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                    entry.FileName == "." || entry.FileName == "..")
                {
                    throw new JsonException("Индекс содержит некорректную запись.");
                }

                if (!names.Add(entry.Name) || !files.Add(entry.FileName))
                {
                    throw new JsonException("В индексе повторяется имя сохранения или файла.");
                }
            }

            return entries;
        }

        public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.FileName);
            string json = File.ReadAllText(path);
            SaveData? save = JsonConvert.DeserializeObject<SaveData>(json);

            if (save is null || save.Position is null || save.Inventory is null)
            {
                throw new JsonException($"Сохранение '{entry.Name}' повреждено.");
            }

            return save;
        }

        public static string GetIndexInfo(List<SaveEntry> entries)
        {
            StringBuilder result = new StringBuilder();
            result.AppendLine($"Сохранений: {entries.Count}");

            foreach (SaveEntry entry in entries)
            {
                result.AppendLine($"- {entry.Name} ({entry.FileName}), {entry.UpdatedAt.ToString(DateFormat)}");
            }

            return result.ToString().TrimEnd();
        }

        public static string GetSaveInfo(SaveEntry entry, SaveData save)
        {
            return $"""
                Имя слота: {entry.Name}
                Файл: {entry.FileName}
                Изменено: {entry.UpdatedAt.ToString(DateFormat)}
                Персонаж: {save.Character}
                Карта: {save.Map}
                Позиция: X={save.Position.X}, Y={save.Position.Y}
                Здоровье: {save.Health}
                Инвентарь: {string.Join(", ", save.Inventory)}
                """;
        }

        public static SaveEntry? FindByName(List<SaveEntry> entries, string name)
        {
            foreach (SaveEntry entry in entries)
            {
                if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }

            return null;
        }

        public static void EditSave(string savesDirectory, string indexPath,
            List<SaveEntry> entries, SaveEntry entry, SaveData save)
        {
            if (save.Health < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(save.Health), "Здоровье не может быть отрицательным.");
            }

            SaveGame(savesDirectory, entry, save);
            entry.UpdatedAt = DateTime.Now;
            SaveIndex(indexPath, entries);
        }

        private static string GetUpdatedText(string? input, string currentValue)
        {
            return string.IsNullOrWhiteSpace(input) ? currentValue : input.Trim();
        }

        private static int GetUpdatedNumber(string? input, int currentValue)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return currentValue;
            }

            if (int.TryParse(input, out int number))
            {
                return number;
            }

            throw new FormatException("Введите целое число. Изменения не сохранены.");
        }

        private static List<string> GetUpdatedInventory(string? input, List<string> currentInventory)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return currentInventory;
            }

            if (input.Trim() == "-")
            {
                return new List<string>();
            }

            string[] items = input.Split(',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return items.Length == 0 ? currentInventory : new List<string>(items);
        }

        public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
        {
            Directory.CreateDirectory(savesDirectory);
            string path = Path.Combine(savesDirectory, entry.FileName);
            string json = JsonConvert.SerializeObject(save, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        public static void SaveIndex(string indexPath, List<SaveEntry> entries)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                DateFormatString = DateFormat
            };

            string json = JsonConvert.SerializeObject(entries, Formatting.Indented, settings);
            File.WriteAllText(indexPath, json);
        }

        public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            string source = Path.Combine(savesDirectory, entry.FileName);
            string destination = Path.Combine(backupsDirectory, entry.FileName);
            Directory.CreateDirectory(backupsDirectory);
            File.Copy(source, destination, overwrite: true);
        }

        public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            // Проверяем JSON копии, прежде чем перезаписывать сохранение.
            LoadSave(backupsDirectory, entry);
            string source = Path.Combine(backupsDirectory, entry.FileName);
            string destination = Path.Combine(savesDirectory, entry.FileName);
            Directory.CreateDirectory(savesDirectory);
            File.Copy(source, destination, overwrite: true);
        }

        public static void DeleteSave(string savesDirectory, string indexPath,
            List<SaveEntry> entries, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.FileName);
            File.Delete(path);
            entries.Remove(entry);
            SaveIndex(indexPath, entries);
        }
    }
}
