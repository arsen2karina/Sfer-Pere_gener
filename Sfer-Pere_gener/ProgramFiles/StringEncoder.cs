using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class StringEncoder
{
    private Dictionary<char, string> encodingMap = new Dictionary<char, string>();
    private Dictionary<string, char> decodingMap = new Dictionary<string, char>();
    private int currentAlphabetIndex = 0;
    private List<string> alphabetNames = new List<string>
    {
        // Öèôðû (0-9)
        "Alphabet0", "Alphabet1", "Alphabet2", "Alphabet3", "Alphabet4",
        "Alphabet5", "Alphabet6", "Alphabet7", "Alphabet8", "Alphabet9",

        // Àíãëèéñêèå çàãëàâíûå (10-35)
        "AlphabetA", "AlphabetB", "AlphabetC", "AlphabetD", "AlphabetE",
        "AlphabetF", "AlphabetG", "AlphabetH", "AlphabetI", "AlphabetJ",
        "AlphabetK", "AlphabetL", "AlphabetM", "AlphabetN", "AlphabetO",
        "AlphabetP", "AlphabetQ", "AlphabetR", "AlphabetS", "AlphabetT",
        "AlphabetU", "AlphabetV", "AlphabetW", "AlphabetX", "AlphabetY",
        "AlphabetZ",

        // Àíãëèéñêèå ñòðî÷íûå (36-61)
        "Alphabet_a", "Alphabet_b", "Alphabet_c", "Alphabet_d", "Alphabet_e",
        "Alphabet_f", "Alphabet_g", "Alphabet_h", "Alphabet_i", "Alphabet_j",
        "Alphabet_k", "Alphabet_l", "Alphabet_m", "Alphabet_n", "Alphabet_o",
        "Alphabet_p", "Alphabet_q", "Alphabet_r", "Alphabet_s", "Alphabet_t",
        "Alphabet_u", "Alphabet_v", "Alphabet_w", "Alphabet_x", "Alphabet_y",
        "Alphabet_z",

        // Ðóññêèå çàãëàâíûå (62-94)
        "AlphabetÀ", "AlphabetÁ", "AlphabetÂ", "AlphabetÃ", "AlphabetÄ",
        "AlphabetÅ", "Alphabet¨", "AlphabetÆ", "AlphabetÇ", "AlphabetÈ",
        "AlphabetÉ", "AlphabetÊ", "AlphabetË", "AlphabetÌ", "AlphabetÍ",
        "AlphabetÎ", "AlphabetÏ", "AlphabetÐ", "AlphabetÑ", "AlphabetÒ",
        "AlphabetÓ", "AlphabetÔ", "AlphabetÕ", "AlphabetÖ", "Alphabet×",
        "AlphabetØ", "AlphabetÙ", "AlphabetÚ", "AlphabetÛ", "AlphabetÜ",
        "AlphabetÝ", "AlphabetÞ", "Alphabetß",

        // Ðóññêèå ñòðî÷íûå (95-127)
        "Alphabet_à", "Alphabet_á", "Alphabet_â", "Alphabet_ã", "Alphabet_ä",
        "Alphabet_å", "Alphabet_¸", "Alphabet_æ", "Alphabet_ç", "Alphabet_è",
        "Alphabet_é", "Alphabet_ê", "Alphabet_ë", "Alphabet_ì", "Alphabet_í",
        "Alphabet_î", "Alphabet_ï", "Alphabet_ð", "Alphabet_ñ", "Alphabet_ò",
        "Alphabet_ó", "Alphabet_ô", "Alphabet_õ", "Alphabet_ö", "Alphabet_÷",
        "Alphabet_ø", "Alphabet_ù", "Alphabet_ú", "Alphabet_û", "Alphabet_ü",
        "Alphabet_ý", "Alphabet_þ", "Alphabet_ÿ"
    };

    private int currentLineNumber = 0;

    public StringEncoder()
    {
        SwitchAlphabet(0);
    }

    public void AddMapping(string code, char character, int alphabetIndex, int lineNumber = 0)
    {
        if (alphabetIndex == currentAlphabetIndex)
        {
            currentLineNumber = lineNumber > 0 ? lineNumber : currentLineNumber + 1;

            encodingMap[character] = code;
            decodingMap[code] = character;
        }
    }

    public void AddMapping(string code, char character, int alphabetIndex)
    {
        AddMapping(code, character, alphabetIndex, currentLineNumber + 1);
    }

    public void SwitchAlphabet(int index)
    {
        if (index < 0 || index >= alphabetNames.Count)
            throw new ArgumentException($"Alphabet index must be between 0 and {alphabetNames.Count - 1}");

        currentAlphabetIndex = index;
        encodingMap.Clear();
        decodingMap.Clear();
        currentLineNumber = 0;

        switch (index)
        {
            // Öèôðû (0-9)
            case 0: Alphabet0.LoadMappings(this); break;
            case 1: Alphabet1.LoadMappings(this); break;
            case 2: Alphabet2.LoadMappings(this); break;
            case 3: Alphabet3.LoadMappings(this); break;
            case 4: Alphabet4.LoadMappings(this); break;
            case 5: Alphabet5.LoadMappings(this); break;
            case 6: Alphabet6.LoadMappings(this); break;
            case 7: Alphabet7.LoadMappings(this); break;
            case 8: Alphabet8.LoadMappings(this); break;
            case 9: Alphabet9.LoadMappings(this); break;

            // Àíãëèéñêèå çàãëàâíûå (10-35)
            case 10: AlphabetA.LoadMappings(this); break;
            case 11: AlphabetB.LoadMappings(this); break;
            case 12: AlphabetC.LoadMappings(this); break;
            case 13: AlphabetD.LoadMappings(this); break;
            case 14: AlphabetE.LoadMappings(this); break;
            case 15: AlphabetF.LoadMappings(this); break;
            case 16: AlphabetG.LoadMappings(this); break;
            case 17: AlphabetH.LoadMappings(this); break;
            case 18: AlphabetI.LoadMappings(this); break;
            case 19: AlphabetJ.LoadMappings(this); break;
            case 20: AlphabetK.LoadMappings(this); break;
            case 21: AlphabetL.LoadMappings(this); break;
            case 22: AlphabetM.LoadMappings(this); break;
            case 23: AlphabetN.LoadMappings(this); break;
            case 24: AlphabetO.LoadMappings(this); break;
            case 25: AlphabetP.LoadMappings(this); break;
            case 26: AlphabetQ.LoadMappings(this); break;
            case 27: AlphabetR.LoadMappings(this); break;
            case 28: AlphabetS.LoadMappings(this); break;
            case 29: AlphabetT.LoadMappings(this); break;
            case 30: AlphabetU.LoadMappings(this); break;
            case 31: AlphabetV.LoadMappings(this); break;
            case 32: AlphabetW.LoadMappings(this); break;
            case 33: AlphabetX.LoadMappings(this); break;
            case 34: AlphabetY.LoadMappings(this); break;
            case 35: AlphabetZ.LoadMappings(this); break;

            // Àíãëèéñêèå ñòðî÷íûå (36-61)
            case 36: Alphabet_a.LoadMappings(this); break;
            case 37: Alphabet_b.LoadMappings(this); break;
            case 38: Alphabet_c.LoadMappings(this); break;
            case 39: Alphabet_d.LoadMappings(this); break;
            case 40: Alphabet_e.LoadMappings(this); break;
            case 41: Alphabet_f.LoadMappings(this); break;
            case 42: Alphabet_g.LoadMappings(this); break;
            case 43: Alphabet_h.LoadMappings(this); break;
            case 44: Alphabet_i.LoadMappings(this); break;
            case 45: Alphabet_j.LoadMappings(this); break;
            case 46: Alphabet_k.LoadMappings(this); break;
            case 47: Alphabet_l.LoadMappings(this); break;
            case 48: Alphabet_m.LoadMappings(this); break;
            case 49: Alphabet_n.LoadMappings(this); break;
            case 50: Alphabet_o.LoadMappings(this); break;
            case 51: Alphabet_p.LoadMappings(this); break;
            case 52: Alphabet_q.LoadMappings(this); break;
            case 53: Alphabet_r.LoadMappings(this); break;
            case 54: Alphabet_s.LoadMappings(this); break;
            case 55: Alphabet_t.LoadMappings(this); break;
            case 56: Alphabet_u.LoadMappings(this); break;
            case 57: Alphabet_v.LoadMappings(this); break;
            case 58: Alphabet_w.LoadMappings(this); break;
            case 59: Alphabet_x.LoadMappings(this); break;
            case 60: Alphabet_y.LoadMappings(this); break;
            case 61: Alphabet_z.LoadMappings(this); break;

            // Ðóññêèå çàãëàâíûå (62-94)
            case 62: AlphabetÀ.LoadMappings(this); break;
            case 63: AlphabetÁ.LoadMappings(this); break;
            case 64: AlphabetÂ.LoadMappings(this); break;
            case 65: AlphabetÃ.LoadMappings(this); break;
            case 66: AlphabetÄ.LoadMappings(this); break;
            case 67: AlphabetÅ.LoadMappings(this); break;
            case 68: Alphabet¨.LoadMappings(this); break;
            case 69: AlphabetÆ.LoadMappings(this); break;
            case 70: AlphabetÇ.LoadMappings(this); break;
            case 71: AlphabetÈ.LoadMappings(this); break;
            case 72: AlphabetÉ.LoadMappings(this); break;
            case 73: AlphabetÊ.LoadMappings(this); break;
            case 74: AlphabetË.LoadMappings(this); break;
            case 75: AlphabetÌ.LoadMappings(this); break;
            case 76: AlphabetÍ.LoadMappings(this); break;
            case 77: AlphabetÎ.LoadMappings(this); break;
            case 78: AlphabetÏ.LoadMappings(this); break;
            case 79: AlphabetÐ.LoadMappings(this); break;
            case 80: AlphabetÑ.LoadMappings(this); break;
            case 81: AlphabetÒ.LoadMappings(this); break;
            case 82: AlphabetÓ.LoadMappings(this); break;
            case 83: AlphabetÔ.LoadMappings(this); break;
            case 84: AlphabetÕ.LoadMappings(this); break;
            case 85: AlphabetÖ.LoadMappings(this); break;
            case 86: Alphabet×.LoadMappings(this); break;
            case 87: AlphabetØ.LoadMappings(this); break;
            case 88: AlphabetÙ.LoadMappings(this); break;
            case 89: AlphabetÚ.LoadMappings(this); break;
            case 90: AlphabetÛ.LoadMappings(this); break;
            case 91: AlphabetÜ.LoadMappings(this); break;
            case 92: AlphabetÝ.LoadMappings(this); break;
            case 93: AlphabetÞ.LoadMappings(this); break;
            case 94: Alphabetß.LoadMappings(this); break;

            // Ðóññêèå ñòðî÷íûå (95-127)
            case 95: Alphabet_à.LoadMappings(this); break;
            case 96: Alphabet_á.LoadMappings(this); break;
            case 97: Alphabet_â.LoadMappings(this); break;
            case 98: Alphabet_ã.LoadMappings(this); break;
            case 99: Alphabet_ä.LoadMappings(this); break;
            case 100: Alphabet_å.LoadMappings(this); break;
            case 101: Alphabet_¸.LoadMappings(this); break;
            case 102: Alphabet_æ.LoadMappings(this); break;
            case 103: Alphabet_ç.LoadMappings(this); break;
            case 104: Alphabet_è.LoadMappings(this); break;
            case 105: Alphabet_é.LoadMappings(this); break;
            case 106: Alphabet_ê.LoadMappings(this); break;
            case 107: Alphabet_ë.LoadMappings(this); break;
            case 108: Alphabet_ì.LoadMappings(this); break;
            case 109: Alphabet_í.LoadMappings(this); break;
            case 110: Alphabet_î.LoadMappings(this); break;
            case 111: Alphabet_ï.LoadMappings(this); break;
            case 112: Alphabet_ð.LoadMappings(this); break;
            case 113: Alphabet_ñ.LoadMappings(this); break;
            case 114: Alphabet_ò.LoadMappings(this); break;
            case 115: Alphabet_ó.LoadMappings(this); break;
            case 116: Alphabet_ô.LoadMappings(this); break;
            case 117: Alphabet_õ.LoadMappings(this); break;
            case 118: Alphabet_ö.LoadMappings(this); break;
            case 119: Alphabet_÷.LoadMappings(this); break;
            case 120: Alphabet_ø.LoadMappings(this); break;
            case 121: Alphabet_ù.LoadMappings(this); break;
            case 122: Alphabet_ú.LoadMappings(this); break;
            case 123: Alphabet_û.LoadMappings(this); break;
            case 124: Alphabet_ü.LoadMappings(this); break;
            case 125: Alphabet_ý.LoadMappings(this); break;
            case 126: Alphabet_þ.LoadMappings(this); break;
            case 127: Alphabet_ÿ.LoadMappings(this); break;
        }
    }

    public string Encode(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return string.Join("", input.Select(c =>
            encodingMap.ContainsKey(c) ? encodingMap[c] : c.ToString()));
    }

    public string Decode(string encoded)
    {
        if (string.IsNullOrEmpty(encoded))
            return string.Empty;

        var result = new StringBuilder();
        int i = 0;

        while (i < encoded.Length)
        {
            bool found = false;

            for (int length = encoded.Length - i; length >= 1; length--)
            {
                string segment = encoded.Substring(i, length);

                if (decodingMap.ContainsKey(segment))
                {
                    result.Append(decodingMap[segment]);
                    i += length;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                result.Append(encoded[i]);
                i++;
            }
        }

        return result.ToString();
    }

    public string EncodeWithKey(string input, string key)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var result = new StringBuilder();
        int keyIndex = 0;

        foreach (char c in input)
        {
            if (encodingMap.ContainsKey(c))
            {
                int alphabetIndex = GetAlphabetIndexFromKey(key, keyIndex);
                SwitchAlphabet(alphabetIndex);
                result.Append(encodingMap[c]);
                keyIndex++;
            }
            else
            {
                result.Append(c);
            }
        }

        SwitchAlphabet(0);
        return result.ToString();
    }

    public string DecodeWithKey(string encoded, string key)
    {
        if (string.IsNullOrEmpty(encoded))
            return string.Empty;

        var result = new StringBuilder();
        int i = 0;
        int keyIndex = 0;

        while (i < encoded.Length)
        {
            bool found = false;

            for (int length = encoded.Length - i; length >= 1; length--)
            {
                string segment = encoded.Substring(i, length);
                int alphabetIndex = GetAlphabetIndexFromKey(key, keyIndex);

                SwitchAlphabet(alphabetIndex);

                if (decodingMap.ContainsKey(segment))
                {
                    result.Append(decodingMap[segment]);
                    i += length;
                    keyIndex++;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                result.Append(encoded[i]);
                i++;
            }
        }

        SwitchAlphabet(0);
        return result.ToString();
    }

    private int GetAlphabetIndexFromKey(string key, int keyIndex)
    {
        if (string.IsNullOrEmpty(key))
            return 0;

        char keyChar = key[keyIndex % key.Length];

        if (char.IsDigit(keyChar))
        {
            return int.Parse(keyChar.ToString()) % 10;
        }
        else if (char.IsLower(keyChar) && keyChar >= 'a' && keyChar <= 'z')
        {
            return (keyChar - 'a' + 36) % alphabetNames.Count;
        }
        else if (char.IsUpper(keyChar) && keyChar >= 'A' && keyChar <= 'Z')
        {
            return (keyChar - 'A' + 10) % alphabetNames.Count;
        }
        else if (char.IsLower(keyChar) && keyChar >= 'à' && keyChar <= 'ÿ')
        {
            return (keyChar - 'à' + 95) % alphabetNames.Count;
        }
        else if (char.IsUpper(keyChar) && keyChar >= 'À' && keyChar <= 'ß')
        {
            return (keyChar - 'À' + 62) % alphabetNames.Count;
        }
        else if (keyChar == '¸')
        {
            return 101;
        }
        else if (keyChar == '¨')
        {
            return 68;
        }
        else
        {
            return 0;
        }
    }

    public int GetCurrentAlphabetIndex()
    {
        return currentAlphabetIndex;
    }

    public string GetCurrentAlphabetName()
    {
        return alphabetNames[currentAlphabetIndex];
    }
}