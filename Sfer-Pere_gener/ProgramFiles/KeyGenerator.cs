using System;
using System.Security.Cryptography;
using System.Text;

public static class KeyGenerator
{
    private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
    private const string DigitChars = "0123456789";
    private const string RussianUppercaseChars = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string RussianLowercaseChars = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    private const string AllChars = UppercaseChars + LowercaseChars + DigitChars + RussianUppercaseChars + RussianLowercaseChars;

    public static string GenerateKey(int length)
    {
        if (length < 1)
            throw new ArgumentException("Key length must be at least 1 character");

        var keyChars = new char[length];
        using (var rng = RandomNumberGenerator.Create())
        {
            byte[] randomBytes = new byte[length * 4];
            rng.GetBytes(randomBytes);

            for (int i = 0; i < length; i++)
            {
                uint randomValue = BitConverter.ToUInt32(randomBytes, i * 4);
                int index = (int)(randomValue % AllChars.Length);
                keyChars[i] = AllChars[index];
            }
        }

        EnsureCharacterSet(keyChars, UppercaseChars);
        EnsureCharacterSet(keyChars, LowercaseChars);
        EnsureCharacterSet(keyChars, DigitChars);
        EnsureCharacterSet(keyChars, RussianUppercaseChars);
        EnsureCharacterSet(keyChars, RussianLowercaseChars);

        return new string(keyChars);
    }

    private static void EnsureCharacterSet(char[] keyChars, string characterSet)
    {
        foreach (char c in keyChars)
        {
            if (characterSet.Contains(c))
                return;
        }

        using (var rng = RandomNumberGenerator.Create())
        {
            byte[] randomByte = new byte[4];
            rng.GetBytes(randomByte);
            uint randomValue = BitConverter.ToUInt32(randomByte, 0);

            int keyIndex = (int)(randomValue % keyChars.Length);
            int setIndex = (int)(randomValue % characterSet.Length);

            keyChars[keyIndex] = characterSet[setIndex];
        }
    }

    public static string GenerateKeyWithCustomLength(int length)
    {
        return GenerateKey(length);
    }
}