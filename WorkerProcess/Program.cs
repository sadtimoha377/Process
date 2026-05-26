namespace WorkerProcess
{
    internal class Program
    {
        static Dictionary<char, char> LoadCipher(string path)
        {
            Dictionary<char, char> table = new Dictionary<char, char>();

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                string[] parts = line.Split(':');

                if (parts.Length == 2)
                {
                    char key = parts[0][0];
                    char value = parts[1][0];

                    table[key] = value;
                }
            }

            return table;
        }

        static void Encrypt(string input, string cipherPath, string output)
        {
            Dictionary<char, char> table = LoadCipher(cipherPath);

            string text = File.ReadAllText(input);

            string result = "";

            foreach (char c in text)
            {
                if (table.ContainsKey(c))
                {
                    result += table[c];
                }
                else
                {
                    result += c;
                }
            }

            File.WriteAllText(output, result);
        }

        static void Decrypt(string input, string cipherPath, string output)
        {
            Dictionary<char, char> table = LoadCipher(cipherPath);

            Dictionary<char, char> reverse = new Dictionary<char, char>();

            foreach (var item in table)
            {
                reverse[item.Value] = item.Key;
            }

            string text = File.ReadAllText(input);

            string result = "";

            foreach (char c in text)
            {
                if (reverse.ContainsKey(c))
                {
                    result += reverse[c];
                }
                else
                {
                    result += c;
                }
            }

            File.WriteAllText(output, result);
        }

        static void Copy(string source, string destination)
        {
            File.Copy(source, destination, true);
        }

        static void Main(string[] args)
        {
            string command = args[0];

            switch (command)
            {
                case "copy":
                    Copy(args[1], args[2]);
                    break;

                case "encrypt":
                    Encrypt(args[1], args[2], args[3]);
                    break;

                case "decrypt":
                    Decrypt(args[1], args[2], args[3]);
                    break;
            }
        }
    }
}