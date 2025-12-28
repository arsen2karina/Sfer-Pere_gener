using System;

public class CommandProcessor
{
    private readonly AppConfig _config;
    private readonly TextOperations _textOps;
    private readonly FileOperations _fileOps;
    private readonly HybridFileManager _hybridFileManager;
    private readonly AlphabetManager _alphabetManager;

    public CommandProcessor(AppConfig config)
    {
        _config = config;
        _textOps = new TextOperations(config);
        _fileOps = new FileOperations(config);
        _hybridFileManager = new HybridFileManager(config);
        _alphabetManager = new AlphabetManager(config);
    }

    public void ProcessCommand(string command)
    {
        string[] parts = command.Split(' ');
        string mainCommand = parts[0].ToLower();

        switch (mainCommand)
        {
            case "/help":
                ShowHelp();
                break;

            case "/lang":
                ToggleLanguage();
                break;

            case "/setmasterkey":
                if (parts.Length > 1)
                    _textOps.SetMasterKey(parts[1]);
                else
                    Console.WriteLine(_config.IsEnglish ? "Usage: /setmasterkey <112_char_key>" : "Использование: /setmasterkey <ключ_112_символов>");
                break;

            case "/genmasterkey":
                _textOps.GenerateMasterKey();
                break;

            case "/showkeys":
                _textOps.DisplayKeyInfo();
                break;

            case "/encrypt":
                if (parts.Length > 1)
                    _textOps.EncryptText(string.Join(" ", parts, 1, parts.Length - 1));
                else
                    Console.WriteLine(_config.IsEnglish ? "Usage: /encrypt <text>" : "Использование: /encrypt <текст>");
                break;

            case "/decrypt":
                if (parts.Length > 1)
                    _textOps.DecryptText(string.Join(" ", parts, 1, parts.Length - 1));
                else
                    Console.WriteLine(_config.IsEnglish ? "Usage: /decrypt <text>" : "Использование: /decrypt <текст>");
                break;

            case "/encryptfile":
                if (parts.Length > 1)
                {
                    _fileOps.EncryptFile(parts[1]);
                }
                else
                    Console.WriteLine(_config.IsEnglish ? "Usage: /encryptfile <filepath>" : "Использование: /encryptfile <путь_к_файлу>");
                break;

            case "/decryptfile":
                if (parts.Length > 1)
                {
                    _fileOps.DecryptFile(parts[1]);
                }
                else
                    Console.WriteLine(_config.IsEnglish ? "Usage: /decryptfile <filepath>" : "Использование: /decryptfile <путь_к_файлу>");
                break;

            case "/createhybrid":
                _hybridFileManager.CreateHybridFile().Wait();
                break;

            case "/extracthybrid":
                _hybridFileManager.ExtractFromHybridFile();
                break;

            case "/clearcon":
                ClearConsole();
                break;

            case "/switchopper":
                _config.IsNumericInterface = true;
                ConfigManager.SaveConfig(_config);
                Console.WriteLine(_config.IsEnglish ? "Switched to numeric interface" : "Переключено на числовой интерфейс");
                break;

            case "/resetalphabets":
                if (parts.Length > 1)
                {
                    _alphabetManager.ResetAlphabetsToZeros(parts[1]);
                }
                else
                {
                    Console.Write(_config.IsEnglish ? "Enter path to alphabet folders: " : "Введите путь к папкам с алфавитами: ");
                    string path = Console.ReadLine();
                    _alphabetManager.ResetAlphabetsToZeros(path);
                }
                break;

            case "/updatealphabets":
                if (parts.Length > 1)
                {
                    _alphabetManager.UpdateAlphabetsWithHashes(parts[1]);
                }
                else
                {
                    Console.Write(_config.IsEnglish ? "Enter path to alphabet folders: " : "Введите путь к папкам с алфавитами: ");
                    string path = Console.ReadLine();
                    _alphabetManager.UpdateAlphabetsWithHashes(path);
                }
                break;

            case "/exit":
                ConfigManager.SaveConfig(_config);
                Environment.Exit(0);
                break;

            default:
                Console.WriteLine(_config.IsEnglish ? "Unknown command. Type /help for available commands." : "Неизвестная команда. Введите /help для списка команд.");
                break;
        }
    }

    private void ShowHelp()
    {
        Console.WriteLine(_config.IsEnglish ? "=== Available Commands ===" : "=== Доступные команды ===");
        Console.WriteLine(_config.IsEnglish ? "/help - Show this help" : "/help - Показать эту справку");
        Console.WriteLine(_config.IsEnglish ? "/lang - Switch language" : "/lang - Переключить язык");
        Console.WriteLine(_config.IsEnglish ? "/setmasterkey <key> - Set master key (112 characters)" : "/setmasterkey <ключ> - Установить мастер-ключ (112 символов)");
        Console.WriteLine(_config.IsEnglish ? "/genmasterkey - Generate random master key" : "/genmasterkey - Сгенерировать случайный мастер-ключ");
        Console.WriteLine(_config.IsEnglish ? "/showkeys - Display key information" : "/showkeys - Показать информацию о ключах");
        Console.WriteLine(_config.IsEnglish ? "/encrypt <text> - Encrypt text" : "/encrypt <текст> - Зашифровать текст");
        Console.WriteLine(_config.IsEnglish ? "/decrypt <text> - Decrypt text" : "/decrypt <текст> - Расшифровать текст");
        Console.WriteLine(_config.IsEnglish ? "/encryptfile <filepath> - Encrypt entire file" : "/encryptfile <путь_к_файлу> - Зашифровать весь файл");
        Console.WriteLine(_config.IsEnglish ? "/decryptfile <filepath> - Decrypt entire file" : "/decryptfile <путь_к_файлу> - Расшифровать весь файл");
        Console.WriteLine(_config.IsEnglish ? "/createhybrid - Create hybrid file (video + archive)" : "/createhybrid - Создать гибридный файл (видео + архив)");
        Console.WriteLine(_config.IsEnglish ? "/extracthybrid - Extract archive from hybrid file" : "/extracthybrid - Извлечь архив из гибридного файла");
        Console.WriteLine(_config.IsEnglish ? "/resetalphabets [path] - Reset alphabet files to zeros" : "/resetalphabets [путь] - Обнулить файлы алфавитов");
        Console.WriteLine(_config.IsEnglish ? "/updatealphabets [path] - Update alphabet files with hashes" : "/updatealphabets [путь] - Обновить файлы алфавитов хэшами");
        Console.WriteLine(_config.IsEnglish ? "/clearcon - Clear console" : "/clearcon - Очистить консоль");
        Console.WriteLine(_config.IsEnglish ? "/switchopper - Switch to numeric interface" : "/switchopper - Переключить на числовой интерфейс");
        Console.WriteLine(_config.IsEnglish ? "/exit - Exit program" : "/exit - Выйти из программы");

        _textOps.DisplayKeyInfo();
    }

    private void ToggleLanguage()
    {
        _config.IsEnglish = !_config.IsEnglish;
        ConfigManager.SaveConfig(_config);
        Console.WriteLine(_config.IsEnglish ? "Language switched to English" : "Язык переключен на русский");
    }

    private void ClearConsole()
    {
        Console.Clear();
        Console.WriteLine(_config.IsEnglish ? "Console cleared" : "Консоль очищена");
    }
}