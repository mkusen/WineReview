using System.Text;

namespace WineReview
{
    internal static class ConsoleLayout
    {
        private const int MinimumWidth = 40;

        public static int Width
        {
            get
            {
                try
                {
                    if (!Console.IsOutputRedirected)
                    {
                        return Math.Max(MinimumWidth, Console.WindowWidth);
                    }
                }
                catch (IOException)
                {
                }
                catch (PlatformNotSupportedException)
                {
                }

                return 80;
            }
        }

        public static void PrintHeader(string title)
        {
            var width = Width;
            var text = $" {title} ";
            var border = new string('*', width);

            Console.WriteLine(border);
            PrintWrapped(text);
            Console.WriteLine(border);
        }

        public static void PrintMenu(string title, params (string Key, string Text)[] items)
        {
            PrintHeader(title);
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Key}. {item.Text}");
            }
            PrintSeparator();
        }

        public static void PrintSeparator()
        {
            Console.WriteLine(new string('*', Width));
        }

        public static void PrintWrapped(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                Console.WriteLine();
                return;
            }

            var width = Width;
            foreach (var line in text.Replace("\r", "").Split('\n'))
            {
                if (line.Length <= width)
                {
                    Console.WriteLine(line);
                    continue;
                }

                var remaining = line;
                while (remaining.Length > width)
                {
                    var breakAt = remaining.LastIndexOf(' ', width - 1);
                    if (breakAt <= 0)
                    {
                        breakAt = width;
                    }

                    Console.WriteLine(remaining[..breakAt].TrimEnd());
                    remaining = remaining[breakAt..].TrimStart();
                }

                if (remaining.Length > 0)
                {
                    Console.WriteLine(remaining);
                }
            }
        }

        public static string ReadRequired(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (input is null)
                {
                    throw new InvalidOperationException("Ulazni tok je zavrsen.");
                }

                input = input.Trim();
                if (input.Length > 0)
                {
                    return input;
                }

                Console.WriteLine("Unos ne smije biti prazan.");
            }
        }

        public static void Clear()
        {
            try
            {
                if (!Console.IsOutputRedirected)
                {
                    Console.Clear();
                }
            }
            catch (IOException)
            {
            }
            catch (PlatformNotSupportedException)
            {
            }
        }
    }
}
