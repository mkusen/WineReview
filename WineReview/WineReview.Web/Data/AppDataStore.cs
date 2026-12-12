using System.Text.Json;
using WineReview.Web.Models;

namespace WineReview.Web.Data;

public sealed class AppDataStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public AppDataStore(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "App_Data", "wine-review.json");
    }

    public async Task<T> ReadAsync<T>(Func<WineReviewData, T> selector)
    {
        await _gate.WaitAsync();
        try
        {
            var data = await LoadAsync();
            return selector(data);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<T> UpdateAsync<T>(Func<WineReviewData, T> update)
    {
        await _gate.WaitAsync();
        try
        {
            var data = await LoadAsync();
            var result = update(data);
            await SaveAsync(data);
            return result;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<WineReviewData> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return CreateInitialData();
        }

        await using var input = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<WineReviewData>(input, JsonOptions)
            ?? throw new InvalidDataException("Wine review data file contains no data.");
    }

    private async Task SaveAsync(WineReviewData data)
    {
        var directory = Path.GetDirectoryName(_filePath)
            ?? throw new InvalidOperationException("The data directory could not be determined.");
        Directory.CreateDirectory(directory);

        var temporaryPath = _filePath + ".tmp";
        await using (var output = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(output, data, JsonOptions);
        }

        File.Move(temporaryPath, _filePath, overwrite: true);
    }

    private static WineReviewData CreateInitialData()
    {
        return new WineReviewData
        {
            Wines =
            [
                new Wine { Id = 1, Maker = "Krauthaker", WineName = "Graševina", YearOfHarvest = "2022", Price = 9.50m },
                new Wine { Id = 2, Maker = "Krauthaker", WineName = "Chardonnay", YearOfHarvest = "2021", Price = 17.50m },
                new Wine { Id = 3, Maker = "Belje", WineName = "Merlot", YearOfHarvest = "2020", Price = 11.50m },
                new Wine { Id = 4, Maker = "Josić", WineName = "Cabernet Sauvignon", YearOfHarvest = "2019", Price = 23.90m }
            ],
            Events =
            [
                new EventPlace { Id = 1, Country = "Hrvatska", City = "Osijek", PlaceName = "Crna svinja", EventName = "Večer vina" },
                new EventPlace { Id = 2, Country = "Hrvatska", City = "Vardarac", PlaceName = "Citadela", EventName = "Vinska degustacija" }
            ]
        };
    }
}
