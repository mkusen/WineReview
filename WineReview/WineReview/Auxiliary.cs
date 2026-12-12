using Newtonsoft.Json;
using WineReview.Model;

namespace WineReview
{
    internal class Auxiliary
    {
        internal static int TestInputNumbers(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message + ": ");
                var input = Console.ReadLine();
                if (input is null)
                {
                    throw new InvalidOperationException("Ulazni tok je zavrsen.");
                }

                if (int.TryParse(input, out var value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine("Unos nije dobar, unos mora biti u rasponu {0} do {1}", min, max);
            }
        }

        internal static List<Reviewer> LoadData()
        {
            var filePath = GetDataFilePath();
            if (!File.Exists(filePath))
            {
                return new List<Reviewer>();
            }

            try
            {
                var json = File.ReadAllText(filePath);
                return JsonConvert.DeserializeObject<List<Reviewer>>(json) ?? new List<Reviewer>();
            }
            catch (IOException)
            {
                Console.WriteLine("Podatke nije moguce procitati iz data.json datoteke.");
                return new List<Reviewer>();
            }
            catch (JsonException)
            {
                Console.WriteLine("data.json nije ispravna JSON datoteka.");
                return new List<Reviewer>();
            }
        }

        internal void SaveData(List<Reviewer> data)
        {
            try
            {
                var filePath = GetDataFilePath();
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var temporaryPath = filePath + ".tmp";
                File.WriteAllText(temporaryPath, JsonConvert.SerializeObject(data, Formatting.Indented));
                File.Move(temporaryPath, filePath, overwrite: true);
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Podatke nije moguce spremiti: {exception.Message}");
                throw;
            }
        }

        private static string GetDataFilePath()
        {
            return Path.Combine(AppContext.BaseDirectory, "data.json");
        }
    }
}
