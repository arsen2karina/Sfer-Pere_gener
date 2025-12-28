using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

public class AlphabetManager
{
    private readonly AppConfig _config;

    public AlphabetManager(AppConfig config)
    {
        _config = config;
    }

    public void ResetAlphabetsToZeros(string basePath)
    {
        try
        {
            Console.WriteLine(_config.IsEnglish ? "=== Reset Alphabets to Zeros ===" : "=== Обнуление алфавитов ===");

            if (!Directory.Exists(basePath))
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Specified folder does not exist!" : "Ошибка: Указанная папка не существует!");
                return;
            }

            string[] subFolders = Directory.GetDirectories(basePath, "Alphabet*");

            if (subFolders.Length == 0)
            {
                Console.WriteLine(_config.IsEnglish ? "No folders with name Alphabet* found" : "Папки с именем Alphabet* не найдены");
                return;
            }

            Console.WriteLine(_config.IsEnglish ? $"Found {subFolders.Length} folders" : $"Найдено {subFolders.Length} папок");

            foreach (string folderPath in subFolders)
            {
                string folderName = Path.GetFileName(folderPath);
                Console.WriteLine(_config.IsEnglish ? $"\nProcessing folder: {folderName}" : $"\nОбработка папки: {folderName}");

                string[] csFiles = Directory.GetFiles(folderPath, "*.cs");

                if (csFiles.Length == 0)
                {
                    Console.WriteLine(_config.IsEnglish ? "No .cs files found in folder" : "В папке не найдено .cs файлов");
                    continue;
                }

                Console.WriteLine(_config.IsEnglish ? $"Found {csFiles.Length} .cs files" : $"Найдено {csFiles.Length} .cs файлов");

                int totalReplacements = 0;

                foreach (string filePath in csFiles)
                {
                    Console.Write(_config.IsEnglish ? $"  Processing file: {Path.GetFileName(filePath)}... " : $"  Обработка файла: {Path.GetFileName(filePath)}... ");
                    int replacements = ReplaceHashWithZerosInFile(filePath);
                    totalReplacements += replacements;
                    Console.WriteLine(_config.IsEnglish ? $"{replacements} replacements" : $"{replacements} замен");
                }

                Console.WriteLine(_config.IsEnglish ? $"Total replacements in folder: {totalReplacements}" : $"Всего замен в папке: {totalReplacements}");
            }

            Console.WriteLine(_config.IsEnglish ? "\nReset to zeros completed!" : "\nОбнуление завершено!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void UpdateAlphabetsWithHashes(string basePath)
    {
        try
        {
            Console.WriteLine(_config.IsEnglish ? "=== Update Alphabets with Hashes ===" : "=== Обновление алфавитов хэшами ===");

            if (!Directory.Exists(basePath))
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Specified folder does not exist!" : "Ошибка: Указанная папка не существует!");
                return;
            }

            if (string.IsNullOrEmpty(_config.AlphabetKey) || _config.AlphabetKey.Length < 80)
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Alphabet key not set. Set master key first." : "Ошибка: Ключ алфавита не установлен. Сначала установите мастер-ключ.");
                return;
            }

            string[] subFolders = Directory.GetDirectories(basePath);

            Console.WriteLine(_config.IsEnglish ? $"Found {subFolders.Length} folders" : $"Найдено {subFolders.Length} папок");

            int foldersToProcess = Math.Min(subFolders.Length, 5);

            for (int i = 0; i < foldersToProcess; i++)
            {
                string folderPath = subFolders[i];
                string folderName = Path.GetFileName(folderPath);

                Console.WriteLine(_config.IsEnglish ? $"\n=== Folder {i + 1}: {folderName} ===" : $"\n=== Папка {i + 1}: {folderName} ===");

                if (i * 16 + 16 > _config.AlphabetKey.Length)
                {
                    Console.WriteLine(_config.IsEnglish ? "Error: Not enough characters in alphabet key!" : "Ошибка: Недостаточно символов в ключе алфавита!");
                    break;
                }

                string seed = _config.AlphabetKey.Substring(i * 16, 16);
                Console.WriteLine(_config.IsEnglish ? $"Using seed: {seed}" : $"Используется seed: {seed}");

                ProcessFolderWithHashes(folderPath, seed);
            }

            Console.WriteLine(_config.IsEnglish ? "\nUpdate with hashes completed!" : "\nОбновление хэшами завершено!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private int ReplaceHashWithZerosInFile(string filePath)
    {
        int replacements = 0;

        try
        {
            string content = File.ReadAllText(filePath, Encoding.UTF8);
            // Изменено с 128 на 64 символа
            string pattern = "\"[а-яА-ЯёЁa-zA-Z0-9]{64}\"";
            var matches = Regex.Matches(content, pattern);
            replacements = matches.Count;

            if (replacements > 0)
            {
                // 64 нуля вместо 128
                string zeros = "\"0000000000000000000000000000000000000000000000000000000000000000\"";
                foreach (Match match in matches)
                {
                    content = content.Remove(match.Index, match.Length)
                                   .Insert(match.Index, zeros);
                }

                File.WriteAllText(filePath, content, Encoding.UTF8);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(_config.IsEnglish ? $"Error: {ex.Message}" : $"Ошибка: {ex.Message}");
        }

        return replacements;
    }

    private void ProcessFolderWithHashes(string folderPath, string seed)
    {
        string[] csFiles = Directory.GetFiles(folderPath, "*.cs");

        if (csFiles.Length == 0)
        {
            Console.WriteLine(_config.IsEnglish ? "No .cs files found in folder" : "В папке не найдено .cs файлов");
            return;
        }

        Console.WriteLine(_config.IsEnglish ? $"Found {csFiles.Length} .cs files" : $"Найдено {csFiles.Length} .cs файлов");

        string currentHash = Generate64CharHash(seed);
        int totalReplacements = 0;

        foreach (string filePath in csFiles)
        {
            Console.Write(_config.IsEnglish ? $"  Processing file: {Path.GetFileName(filePath)}... " : $"  Обработка файла: {Path.GetFileName(filePath)}... ");
            int replacements = ReplaceZerosWithHashInFile(filePath, ref currentHash);
            totalReplacements += replacements;
            Console.WriteLine(_config.IsEnglish ? $"{replacements} replacements" : $"{replacements} замен");
        }

        Console.WriteLine(_config.IsEnglish ? $"Total replacements in folder: {totalReplacements}" : $"Всего замен в папке: {totalReplacements}");
    }

    private int ReplaceZerosWithHashInFile(string filePath, ref string currentHash)
    {
        int replacements = 0;

        try
        {
            string content = File.ReadAllText(filePath, Encoding.UTF8);
            // 64 нуля вместо 128
            string zeros = "0000000000000000000000000000000000000000000000000000000000000000";
            string regexPattern = Regex.Escape($"\"{zeros}\"");
            var matches = Regex.Matches(content, regexPattern);
            replacements = matches.Count;

            if (replacements > 0)
            {
                foreach (Match match in matches)
                {
                    content = content.Remove(match.Index, match.Length)
                                   .Insert(match.Index, $"\"{currentHash}\"");
                    currentHash = Generate64CharHash(currentHash);
                }

                File.WriteAllText(filePath, content, Encoding.UTF8);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(_config.IsEnglish ? $"Error: {ex.Message}" : $"Ошибка: {ex.Message}");
        }

        return replacements;
    }

    private string Generate64CharHash(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(inputBytes);

            string charSet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
                            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
                            "abcdefghijklmnopqrstuvwxyz" +
                            "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                            "0123456789";

            StringBuilder result = new StringBuilder(64); // Изменено с 128 на 64

            for (int i = 0; i < 64; i++) // Изменено с 128 на 64
            {
                byte b = hashBytes[i % hashBytes.Length];
                int mixedValue = (b + i) % charSet.Length;
                result.Append(charSet[mixedValue]);
            }

            return result.ToString();
        }
    }
}