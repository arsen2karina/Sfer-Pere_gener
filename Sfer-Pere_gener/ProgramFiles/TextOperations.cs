using System;

public class TextOperations
{
    private readonly AppConfig _config;
    private static readonly StringEncoder encoder = new StringEncoder();
    private static readonly XorEncryptor xorEncryptor = new XorEncryptor();

    public TextOperations(AppConfig config)
    {
        _config = config;
    }

    public void EncryptText(string input)
    {
        if (string.IsNullOrEmpty(_config.MasterKey) || _config.MasterKey.Length < 112)
        {
            Console.WriteLine(_config.IsEnglish ? "Error: Master key not set or invalid. Use /setmasterkey or option 3 to set master key (112 chars)." : "Ошибка: Мастер-ключ не установлен или неверен. Используйте /setmasterkey или опцию 3 для установки мастер-ключа (112 символов).");
            return;
        }

        ExtractKeysFromMasterKey();

        string encrypted = encoder.EncodeWithKey(input, _config.EncryptionKey);
        string finalEncrypted = xorEncryptor.Encrypt(encrypted, _config.XorKey);

        Console.WriteLine(_config.IsEnglish ? "Encrypted: " + finalEncrypted : "Зашифровано: " + finalEncrypted);
    }

    public void DecryptText(string encoded)
    {
        if (string.IsNullOrEmpty(_config.MasterKey) || _config.MasterKey.Length < 112)
        {
            Console.WriteLine(_config.IsEnglish ? "Error: Master key not set or invalid. Use /setmasterkey or option 3 to set master key (112 chars)." : "Ошибка: Мастер-ключ не установлен или неверен. Используйте /setmasterkey или опцию 3 для установки мастер-ключа (112 символов).");
            return;
        }

        ExtractKeysFromMasterKey();

        string decryptedFromXor = xorEncryptor.Decrypt(encoded, _config.XorKey);
        string finalDecrypted = encoder.DecodeWithKey(decryptedFromXor, _config.EncryptionKey);

        Console.WriteLine(_config.IsEnglish ? "Decrypted: " + finalDecrypted : "Расшифровано: " + finalDecrypted);
    }

    public void SetMasterKey(string key)
    {
        if (key.Length != 112)
        {
            Console.WriteLine(_config.IsEnglish ? "Error: Master key must be exactly 112 characters long." : "Ошибка: Мастер-ключ должен содержать ровно 112 символов.");
            return;
        }

        _config.MasterKey = key;
        ExtractKeysFromMasterKey();
        ConfigManager.SaveConfig(_config);
        Console.WriteLine(_config.IsEnglish ? $"Master key set successfully!" : $"Мастер-ключ успешно установлен!");
    }

    public void GenerateMasterKey()
    {
        string generatedKey = KeyGenerator.GenerateKey(112);
        _config.MasterKey = generatedKey;
        ExtractKeysFromMasterKey();
        ConfigManager.SaveConfig(_config);
        Console.WriteLine(_config.IsEnglish ? $"Generated master key: {generatedKey}" : $"Сгенерированный мастер-ключ: {generatedKey}");
    }

    public void DisplayKeyInfo()
    {
        if (string.IsNullOrEmpty(_config.MasterKey))
        {
            Console.WriteLine(_config.IsEnglish ? "Master key: NOT SET" : "Мастер-ключ: НЕ УСТАНОВЛЕН");
            return;
        }

        Console.WriteLine(_config.IsEnglish ? $"Master key (112 chars): {_config.MasterKey}" : $"Мастер-ключ (112 символов): {_config.MasterKey}");
        Console.WriteLine(_config.IsEnglish ? $"Encryption key (first 16): {_config.EncryptionKey}" : $"Ключ шифрования (первые 16): {_config.EncryptionKey}");
        Console.WriteLine(_config.IsEnglish ? $"XOR key (next 16): {_config.XorKey}" : $"XOR ключ (следующие 16): {_config.XorKey}");
        Console.WriteLine(_config.IsEnglish ? $"Alphabet key (last 80): {_config.AlphabetKey}" : $"Ключ алфавита (последние 80): {_config.AlphabetKey}");
    }

    private void ExtractKeysFromMasterKey()
    {
        if (_config.MasterKey.Length >= 112)
        {
            _config.EncryptionKey = _config.MasterKey.Substring(0, 16);
            _config.XorKey = _config.MasterKey.Substring(16, 16);
            _config.AlphabetKey = _config.MasterKey.Substring(32, 80);
        }
    }
}