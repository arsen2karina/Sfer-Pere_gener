using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

public class HybridFileManager
{
    private readonly AppConfig _config;

    private static readonly List<string> SupportedVideoFormats = new List<string>
    {
        ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm", ".m4v"
    };

    public HybridFileManager(AppConfig config)
    {
        _config = config;
    }

    public async Task CreateHybridFile()
    {
        try
        {
            Console.Write(_config.IsEnglish ? "Enter path to video file: " : "Введите путь к видеофайлу: ");
            var videoPath = Console.ReadLine();

            Console.Write(_config.IsEnglish ? "Enter path to archive file (.rar, .zip, .7z): " : "Введите путь к архивному файлу (.rar, .zip, .7z): ");
            var archivePath = Console.ReadLine();

            Console.Write(_config.IsEnglish ? "Enter output folder path: " : "Введите путь к папке для сохранения: ");
            var outputFolder = Console.ReadLine();

            if (string.IsNullOrEmpty(videoPath) || !File.Exists(videoPath))
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Video file not found" : "Ошибка: Видеофайл не найден");
                return;
            }

            if (string.IsNullOrEmpty(archivePath) || !File.Exists(archivePath))
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Archive file not found" : "Ошибка: Архивный файл не найден");
                return;
            }

            if (string.IsNullOrEmpty(outputFolder) || !Directory.Exists(outputFolder))
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Output folder not found" : "Ошибка: Папка для сохранения не найдена");
                return;
            }

            var videoExtension = Path.GetExtension(videoPath).ToLower();
            if (!SupportedVideoFormats.Contains(videoExtension))
            {
                Console.WriteLine(_config.IsEnglish ?
                    $"Warning: Video format {videoExtension} may not be supported" :
                    $"Предупреждение: Видеоформат {videoExtension} может не поддерживаться");
                Console.Write(_config.IsEnglish ? "Continue anyway? (y/n): " : "Продолжить в любом случае? (y/n): ");
                var response = Console.ReadLine();
                if (response?.ToLower() != "y")
                    return;
            }

            Console.WriteLine(_config.IsEnglish ? "Creating hybrid file..." : "Создание гибридного файла...");

            byte[] videoData;
            using (var videoStream = File.OpenRead(videoPath))
            {
                videoData = new byte[videoStream.Length];
                await videoStream.ReadAsync(videoData, 0, videoData.Length);
            }

            byte[] archiveData;
            using (var archiveStream = File.OpenRead(archivePath))
            {
                archiveData = new byte[archiveStream.Length];
                await archiveStream.ReadAsync(archiveData, 0, archiveData.Length);
            }

            var videoFileName = Path.GetFileNameWithoutExtension(videoPath);
            var archiveFileName = Path.GetFileNameWithoutExtension(archivePath);
            var outputFileName = $"{videoFileName}_with_{archiveFileName}{videoExtension}";
            var outputPath = Path.Combine(outputFolder, outputFileName);

            using (var outputStream = File.Create(outputPath))
            {
                await outputStream.WriteAsync(videoData, 0, videoData.Length);

                var marker = System.Text.Encoding.UTF8.GetBytes("HIDDEN_ARCHIVE_START:");
                await outputStream.WriteAsync(marker, 0, marker.Length);

                await outputStream.WriteAsync(archiveData, 0, archiveData.Length);
            }

            Console.WriteLine(_config.IsEnglish ?
                $"Hybrid file created: {outputPath}" :
                $"Гибридный файл создан: {outputPath}");
            Console.WriteLine(_config.IsEnglish ?
                $"Video size: {videoData.Length} bytes" :
                $"Размер видео: {videoData.Length} байт");
            Console.WriteLine(_config.IsEnglish ?
                $"Archive size: {archiveData.Length} bytes" :
                $"Размер архива: {archiveData.Length} байт");

            await TestVideoPlayback(outputPath, videoExtension);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void ExtractFromHybridFile()
    {
        try
        {
            Console.Write(_config.IsEnglish ? "Enter path to hybrid file: " : "Введите путь к гибридному файлу: ");
            var hybridPath = Console.ReadLine();

            Console.Write(_config.IsEnglish ? "Enter output folder path: " : "Введите путь к папке для сохранения: ");
            var outputFolder = Console.ReadLine();

            if (string.IsNullOrEmpty(hybridPath) || !File.Exists(hybridPath))
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Hybrid file not found" : "Ошибка: Гибридный файл не найден");
                return;
            }

            if (string.IsNullOrEmpty(outputFolder) || !Directory.Exists(outputFolder))
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Output folder not found" : "Ошибка: Папка для сохранения не найдена");
                return;
            }

            Console.WriteLine(_config.IsEnglish ?
                "Extracting archive from hybrid file..." :
                "Извлечение архива из гибридного файла...");

            byte[] hybridData = File.ReadAllBytes(hybridPath);

            var marker = System.Text.Encoding.UTF8.GetBytes("HIDDEN_ARCHIVE_START:");
            int archiveStartIndex = FindSequence(hybridData, marker);

            if (archiveStartIndex == -1)
            {
                Console.WriteLine(_config.IsEnglish ?
                    "Error: Archive marker not found in the file" :
                    "Ошибка: Маркер архива не найден в файле");
                return;
            }

            int archiveDataStart = archiveStartIndex + marker.Length;
            int archiveSize = hybridData.Length - archiveDataStart;

            if (archiveSize <= 0)
            {
                Console.WriteLine(_config.IsEnglish ? "Error: No archive data found" : "Ошибка: Данные архива не найдены");
                return;
            }

            byte[] archiveData = new byte[archiveSize];
            Array.Copy(hybridData, archiveDataStart, archiveData, 0, archiveSize);

            string archiveType = DetectArchiveType(archiveData);
            var hybridFileName = Path.GetFileNameWithoutExtension(hybridPath);
            var outputFileName = $"{hybridFileName}_extracted.{GetArchiveExtension(archiveType)}";
            var outputPath = Path.Combine(outputFolder, outputFileName);

            File.WriteAllBytes(outputPath, archiveData);

            Console.WriteLine(_config.IsEnglish ?
                $"Archive extracted: {outputPath}" :
                $"Архив извлечен: {outputPath}");
            Console.WriteLine(_config.IsEnglish ?
                $"Archive size: {archiveSize} bytes" :
                $"Размер архива: {archiveSize} байт");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private int FindSequence(byte[] source, byte[] pattern)
    {
        for (int i = 0; i < source.Length - pattern.Length; i++)
        {
            bool found = true;
            for (int j = 0; j < pattern.Length; j++)
            {
                if (source[i + j] != pattern[j])
                {
                    found = false;
                    break;
                }
            }
            if (found)
                return i;
        }
        return -1;
    }

    private string DetectArchiveType(byte[] data)
    {
        if (data.Length >= 4)
        {
            if (data[0] == 0x52 && data[1] == 0x61 && data[2] == 0x72 && data[3] == 0x21)
                return "RAR";

            if (data[0] == 0x50 && data[1] == 0x4B)
                return "ZIP";

            if (data[0] == 0x37 && data[1] == 0x7A)
                return "7Z";
        }
        return "Unknown";
    }

    private string GetArchiveExtension(string archiveType)
    {
        switch (archiveType.ToUpper())
        {
            case "RAR": return "rar";
            case "ZIP": return "zip";
            case "7Z": return "7z";
            default: return "bin";
        }
    }

    private async Task TestVideoPlayback(string filePath, string extension)
    {
        Console.WriteLine(_config.IsEnglish ?
            "Testing video playback capability..." :
            "Проверка возможности воспроизведения видео...");

        try
        {
            byte[] header = new byte[12];
            using (var stream = File.OpenRead(filePath))
            {
                await stream.ReadAsync(header, 0, header.Length);
            }

            bool isValid = false;
            string formatName = "";

            switch (extension.ToLower())
            {
                case ".mp4":
                case ".m4v":

                    if (header[4] == 'f' && header[5] == 't' && header[6] == 'y' && header[7] == 'p')
                    {
                        isValid = true;
                        formatName = "MP4";
                    }
                    break;
                case ".avi":

                    if (header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F')
                    {
                        isValid = true;
                        formatName = "AVI";
                    }
                    break;
                case ".mkv":

                    if (header[0] == 0x1A && header[1] == 0x45 && header[2] == 0xDF && header[3] == 0xA3)
                    {
                        isValid = true;
                        formatName = "MKV";
                    }
                    break;
                case ".mov":

                    if (header[4] == 'f' && header[5] == 't' && header[6] == 'y' && header[7] == 'p')
                    {
                        isValid = true;
                        formatName = "MOV";
                    }
                    break;
                default:
                    Console.WriteLine(_config.IsEnglish ?
                        $"⚠ Cannot verify structure for {extension} format" :
                        $"⚠ Не удалось проверить структуру для формата {extension}");
                    return;
            }

            if (isValid)
            {
                Console.WriteLine(_config.IsEnglish ?
                    $"✓ File has valid {formatName} structure" :
                    $"✓ Файл имеет корректную структуру {formatName}");
            }
            else
            {
                Console.WriteLine(_config.IsEnglish ?
                    $"⚠ File may not play correctly as {formatName}" :
                    $"⚠ Файл может некорректно воспроизводиться как {formatName}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(_config.IsEnglish ?
                $"⚠ Could not verify video structure: {ex.Message}" :
                $"⚠ Не удалось проверить структуру видео: {ex.Message}");
        }
    }
}