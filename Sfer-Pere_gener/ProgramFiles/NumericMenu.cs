using System;

public class NumericMenu
{
    private readonly AppConfig _config;
    private readonly TextOperations _textOps;
    private readonly FileOperations _fileOps;
    private readonly HybridFileManager _hybridFileManager;
    private readonly AlphabetManager _alphabetManager;

    public NumericMenu(AppConfig config)
    {
        _config = config;
        _textOps = new TextOperations(config);
        _fileOps = new FileOperations(config);
        _hybridFileManager = new HybridFileManager(config);
        _alphabetManager = new AlphabetManager(config);
    }

    public void Show()
    {
        Console.Clear();
        Console.WriteLine("\n" + (_config.IsEnglish ? "=== Numeric Interface ===" : "=== Числовой интерфейс ==="));

        // Показываем информацию о ключах
        if (!string.IsNullOrEmpty(_config.MasterKey))
        {
            Console.WriteLine(_config.IsEnglish ? $"Master key: Set ({_config.MasterKey.Length} chars)" : $"Мастер-ключ: Установлен ({_config.MasterKey.Length} символов)");
        }
        else
        {
            Console.WriteLine(_config.IsEnglish ? "Master key: NOT SET" : "Мастер-ключ: НЕ УСТАНОВЛЕН");
        }

        Console.WriteLine("====================================");
        Console.WriteLine(_config.IsEnglish ? "1. Encrypt text" : "1. Зашифровать текст");
        Console.WriteLine(_config.IsEnglish ? "2. Decrypt text" : "2. Расшифровать текст");
        Console.WriteLine(_config.IsEnglish ? "3. Set master key (112 characters)" : "3. Установить мастер-ключ (112 символов)");
        Console.WriteLine(_config.IsEnglish ? "4. Generate master key" : "4. Сгенерировать мастер-ключ");
        Console.WriteLine(_config.IsEnglish ? "5. Show key information" : "5. Показать информацию о ключах");
        Console.WriteLine(_config.IsEnglish ? "6. Encrypt file" : "6. Зашифровать файл");
        Console.WriteLine(_config.IsEnglish ? "7. Decrypt file" : "7. Расшифровать файл");
        Console.WriteLine(_config.IsEnglish ? "8. Switch language" : "8. Переключить язык");
        Console.WriteLine(_config.IsEnglish ? "9. Clear console" : "9. Очистить консоль");
        Console.WriteLine(_config.IsEnglish ? "10. Show help" : "10. Показать справку");
        Console.WriteLine(_config.IsEnglish ? "11. Create hybrid file (video + archive)" : "11. Создать гибридный файл (видео + архив)");
        Console.WriteLine(_config.IsEnglish ? "12. Extract from hybrid file" : "12. Извлечь из гибридного файла");
        Console.WriteLine(_config.IsEnglish ? "13. Reset alphabet files to zeros" : "13. Обнулить файлы алфавитов");
        Console.WriteLine(_config.IsEnglish ? "14. Update alphabet files with hashes" : "14. Обновить файлы алфавитов хэшами");
        Console.WriteLine(_config.IsEnglish ? "15. Return to command interface" : "15. Вернуться к командному интерфейсу");
        Console.WriteLine(_config.IsEnglish ? "0. Exit" : "0. Выход");
        Console.WriteLine("====================================");

        Console.Write(_config.IsEnglish ? "Select an option (0-15): " : "Выберите опцию (0-15): ");
        string choice = Console.ReadLine();

        ProcessChoice(choice);
    }

    private void ProcessChoice(string choice)
    {
        switch (choice)
        {
            case "1":
                Console.Write(_config.IsEnglish ? "Enter text to encrypt: " : "Введите текст для шифрования: ");
                string textToEncrypt = Console.ReadLine();
                _textOps.EncryptText(textToEncrypt);
                break;

            case "2":
                Console.Write(_config.IsEnglish ? "Enter text to decrypt: " : "Введите текст для расшифровки: ");
                string textToDecrypt = Console.ReadLine();
                _textOps.DecryptText(textToDecrypt);
                break;

            case "3":
                Console.Write(_config.IsEnglish ? "Enter master key (112 characters): " : "Введите мастер-ключ (112 символов): ");
                string masterKey = Console.ReadLine();
                _textOps.SetMasterKey(masterKey);
                break;

            case "4":
                _textOps.GenerateMasterKey();
                break;

            case "5":
                _textOps.DisplayKeyInfo();
                break;

            case "6":
                Console.Write(_config.IsEnglish ? "Enter file path to encrypt: " : "Введите путь к файлу для шифрования: ");
                string encryptFilePath = Console.ReadLine();
                _fileOps.EncryptFile(encryptFilePath);
                break;

            case "7":
                Console.Write(_config.IsEnglish ? "Enter file path to decrypt: " : "Введите путь к файлу для расшифровки: ");
                string decryptFilePath = Console.ReadLine();
                _fileOps.DecryptFile(decryptFilePath);
                break;

            case "8":
                ToggleLanguage();
                break;

            case "9":
                ClearConsole();
                break;

            case "10":
                ShowHelp();
                break;

            case "11":
                _hybridFileManager.CreateHybridFile().Wait();
                break;

            case "12":
                _hybridFileManager.ExtractFromHybridFile();
                break;

            case "13":
                Console.Write(_config.IsEnglish ? "Enter path to alphabet folders: " : "Введите путь к папкам с алфавитами: ");
                string resetPath = Console.ReadLine();
                _alphabetManager.ResetAlphabetsToZeros(resetPath);
                break;

            case "14":
                Console.Write(_config.IsEnglish ? "Enter path to alphabet folders: " : "Введите путь к папкам с алфавитами: ");
                string updatePath = Console.ReadLine();
                _alphabetManager.UpdateAlphabetsWithHashes(updatePath);
                break;

            case "15":
                _config.IsNumericInterface = false;
                ConfigManager.SaveConfig(_config);
                Console.WriteLine(_config.IsEnglish ? "Switched to command interface" : "Переключено на командный интерфейс");
                break;

            case "0":
                ConfigManager.SaveConfig(_config);
                Environment.Exit(0);
                break;

            default:
                Console.WriteLine(_config.IsEnglish ? "Invalid option!" : "Неверная опция!");
                break;
        }

        if (_config.IsNumericInterface && choice != "0" && choice != "15")
        {
            Console.WriteLine(_config.IsEnglish ? "\nPress any key to continue..." : "\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    private void ShowHelp()
    {
        var processor = new CommandProcessor(_config);
        processor.ProcessCommand("/help");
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