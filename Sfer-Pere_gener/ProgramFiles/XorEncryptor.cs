using System;
using System.Text;

public class XorEncryptor
{
    public string Encrypt(string input, string key)
    {
        if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(key))
            return input;

        byte[] inputBytes = Encoding.UTF8.GetBytes(input);
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] outputBytes = new byte[inputBytes.Length];

        for (int i = 0; i < inputBytes.Length; i++)
        {
            outputBytes[i] = (byte)(inputBytes[i] ^ keyBytes[i % keyBytes.Length]);
        }

        return Convert.ToBase64String(outputBytes);
    }

    public string Decrypt(string encrypted, string key)
    {
        if (string.IsNullOrEmpty(encrypted) || string.IsNullOrEmpty(key))
            return encrypted;

        try
        {
            byte[] inputBytes = Convert.FromBase64String(encrypted);
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] outputBytes = new byte[inputBytes.Length];

            for (int i = 0; i < inputBytes.Length; i++)
            {
                outputBytes[i] = (byte)(inputBytes[i] ^ keyBytes[i % keyBytes.Length]);
            }

            return Encoding.UTF8.GetString(outputBytes);
        }
        catch (FormatException)
        {
            return encrypted;
        }
    }
}