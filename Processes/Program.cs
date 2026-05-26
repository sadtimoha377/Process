using System.Diagnostics;

namespace ProcessRunner
{
    internal class Program
    {
        static void RunProcess(string arguments, string commandName)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = @"C:\Users\mcalchemist\source\repos\Processes\WorkerProcess\bin\Debug\net10.0\WorkerProcess.exe",
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = false
            };

            using var process = Process.Start(startInfo);

            Console.Clear();
            Console.WriteLine($"Waiting for command: {commandName}");

            process.WaitForExit();

            Console.Clear();
            Console.WriteLine($"{commandName} completed successfully");
            Console.WriteLine("Press Enter to continue...");

            Console.ReadLine();
        }

        static void CopyFile()
        {
            Console.Write("Source file path: ");
            string source = Console.ReadLine();

            Console.Write("Destination file path: ");
            string destination = Console.ReadLine();

            RunProcess($"copy \"{source}\" \"{destination}\"", "Copy File");
        }

        static void EncryptFile()
        {
            Console.Write("File path: ");
            string file = Console.ReadLine();

            Console.Write("Cipher table path: ");
            string cipher = Console.ReadLine();

            Console.Write("Encrypted file path: ");
            string output = Console.ReadLine();

            RunProcess($"encrypt \"{file}\" \"{cipher}\" \"{output}\"", "Encrypt File");
        }

        static void DecryptFile()
        {
            Console.Write("File path: ");
            string file = Console.ReadLine();

            Console.Write("Cipher table path: ");
            string cipher = Console.ReadLine();

            Console.Write("Decrypted file path: ");
            string output = Console.ReadLine();

            RunProcess($"decrypt \"{file}\" \"{cipher}\" \"{output}\"", "Decrypt File");
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("1 - Copy File");
                Console.WriteLine("2 - Encrypt File");
                Console.WriteLine("3 - Decrypt File");
                Console.WriteLine("0 - Exit");

                Console.Write("Select option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CopyFile();
                        break;

                    case "2":
                        EncryptFile();
                        break;

                    case "3":
                        DecryptFile();
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}