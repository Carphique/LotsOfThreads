namespace LotsOfThreads
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть шлях до текстового файлу: ");
            string inputPath = Console.ReadLine() ?? "";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Файл не знайдено");
                return;
            }

            Console.Write("Введіть ключ (число зсуву, наприклад 3): ");
            if (!int.TryParse(Console.ReadLine(), out int shift))
            {
                Console.WriteLine("Некоректний ключ.");
                return;
            }

            string outputPath = Path.Combine(
                Path.GetDirectoryName(inputPath)!,
                Path.GetFileNameWithoutExtension(inputPath) + "_encrypted" + Path.GetExtension(inputPath)
            );

            var cts = new CancellationTokenSource();

            Thread thread = new Thread(() =>
            {
                EncryptFile(inputPath, outputPath, shift, cts.Token);
            });

            Console.WriteLine("Починаємо шифрування у потоці");
            thread.Start();

            Console.WriteLine("Натисніть будь-яку клавішу, щоб скасувати шифрування");
            Console.ReadKey();
            cts.Cancel();

            thread.Join();
            Console.WriteLine("Програма завершила роботу. Натисніть будь-яку клавішу для виходу");
            Console.ReadKey();
        }

        static void EncryptFile(string input, string output, int shift, CancellationToken token)
        {
            try
            {
                string text = File.ReadAllText(input);
                char[] result = new char[text.Length];

                for (int i = 0; i < text.Length; i++)
                {
                    if (token.IsCancellationRequested)
                    {
                        Console.WriteLine("\nШифрування скасовано");
                        return;
                    }

                    char c = text[i];
                    if (char.IsLetter(c))
                    {
                        char baseChar = char.IsUpper(c) ? 'A' : 'a';
                        c = (char)(((c + shift - baseChar + 26) % 26) + baseChar);
                    }
                    result[i] = c;

                    Thread.Sleep(1);
                }

                File.WriteAllText(output, new string(result));
                Console.WriteLine($"\nФайл зашифровано! Збережено як: {output}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nСталася помилка: {ex.Message}");
            }
        }
    }
}