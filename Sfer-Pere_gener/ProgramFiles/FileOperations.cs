using System;
using System.IO;

public class FileOperations
{
    private readonly AppConfig _config;
    private static readonly StringEncoder encoder = new StringEncoder();
    private static readonly XorEncryptor xorEncryptor = new XorEncryptor();

    public FileOperations(AppConfig config)
    {
        _config = config;
    }

    public void EncryptFile(string filePath)
    {
        try
        {
            if (string.IsNullOrEmpty(_config.MasterKey) || _config.MasterKey.Length < 112)
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Master key not set or invalid. Use /setmasterkey or option 3 to set master key (112 chars)." : "Ошибка: Мастер-ключ не установлен или неверен. Используйте /setmasterkey или опцию 3 для установки мастер-ключа (112 символов).");
                return;
            }

            if (!File.Exists(filePath))
            {
                Console.WriteLine(_config.IsEnglish ? "File not found!" : "Файл не найден!");
                return;
            }

            string originalContent = File.ReadAllText(filePath);
            string encryptedContent = encoder.EncodeWithKey(originalContent, _config.EncryptionKey);
            string finalEncryptedContent = xorEncryptor.Encrypt(encryptedContent, _config.XorKey);

            string encryptedFilePath = Path.Combine(
                Path.GetDirectoryName(filePath),
                Path.GetFileNameWithoutExtension(filePath) + "_encrypted" + Path.GetExtension(filePath)
            );

            File.WriteAllText(encryptedFilePath, finalEncryptedContent);
            Console.WriteLine(_config.IsEnglish ? $"File encrypted and saved as: {encryptedFilePath}" : $"Файл зашифрован и сохранен как: {encryptedFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void DecryptFile(string filePath)
    {
        try
        {
            if (string.IsNullOrEmpty(_config.MasterKey) || _config.MasterKey.Length < 112)
            {
                Console.WriteLine(_config.IsEnglish ? "Error: Master key not set or invalid. Use /setmasterkey or option 3 to set master key (112 chars)." : "Ошибка: Мастер-ключ не установлен или неверен. Используйте /setmasterkey или опцию 3 для установки мастер-ключа (112 символов).");
                return;
            }

            if (!File.Exists(filePath))
            {
                Console.WriteLine(_config.IsEnglish ? "File not found!" : "Файл не найден!");
                return;
            }

            string encryptedContent = File.ReadAllText(filePath);
            string decryptedFromXor = xorEncryptor.Decrypt(encryptedContent, _config.XorKey);
            string finalDecryptedContent = encoder.DecodeWithKey(decryptedFromXor, _config.EncryptionKey);

            string decryptedFilePath = Path.Combine(
                Path.GetDirectoryName(filePath),
                Path.GetFileNameWithoutExtension(filePath) + "_decrypted" + Path.GetExtension(filePath)
            );

            File.WriteAllText(decryptedFilePath, finalDecryptedContent);
            Console.WriteLine(_config.IsEnglish ? $"File decrypted and saved as: {decryptedFilePath}" : $"Файл расшифрован и сохранен как: {decryptedFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}