using System;

interface ICipher
{
    string encode(string text);
    string decode(string text);
}

class ACipher : ICipher
{
    string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

    public string encode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            int index = alphabet.IndexOf(char.ToUpper(c));

            if (index != -1)
            {
                char newChar = alphabet[(index + 1) % alphabet.Length];

                if (char.IsLower(c))
                    newChar = char.ToLower(newChar);

                result += newChar;
            }
            else
                result += c;
        }

        return result;
    }

    public string decode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            int index = alphabet.IndexOf(char.ToUpper(c));

            if (index != -1)
            {
                char newChar = alphabet[(index - 1 + alphabet.Length) % alphabet.Length];

                if (char.IsLower(c))
                    newChar = char.ToLower(newChar);

                result += newChar;
            }
            else
                result += c;
        }

        return result;
    }
}

class BCipher : ICipher
{
    string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

    public string encode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            int index = alphabet.IndexOf(char.ToUpper(c));

            if (index != -1)
            {
                char newChar = alphabet[alphabet.Length - 1 - index];

                if (char.IsLower(c))
                    newChar = char.ToLower(newChar);

                result += newChar;
            }
            else
                result += c;
        }

        return result;
    }

    public string decode(string text)
    {
        return encode(text);
    }
}

class Program
{
    static void Main()
    {
        ICipher a = new ACipher();
        ICipher b = new BCipher();

        Console.Write("Введите строку: ");
        string text = Console.ReadLine();

        string encryptedA = a.encode(text);
        Console.WriteLine("ACipher шифрование: " + encryptedA);
        Console.WriteLine("ACipher дешифрование: " + a.decode(encryptedA));

        string encryptedB = b.encode(text);
        Console.WriteLine("BCipher шифрование: " + encryptedB);
        Console.WriteLine("BCipher дешифрование: " + b.decode(encryptedB));
    }
}
