using Microsoft.AspNetCore.Mvc.RazorPages;
using WineReview.Web.Data;
using WineReview.Web.Models;

namespace WineReview.Web.Pages;

public class IndexModel(AppDataStore store) : PageModel
{
    public int WineCount { get; private set; }
    public int ReviewCount { get; private set; }
    public int EventCount { get; private set; }
    public IReadOnlyList<Wine> FeaturedWines { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var dashboard = await store.ReadAsync(data => new
        {
            WineCount = data.Wines.Count,
            ReviewCount = data.Tastings.Count,
            EventCount = data.Events.Count,
            FeaturedWines = data.Wines.Take(4).ToArray()
        });

        WineCount = dashboard.WineCount;
        ReviewCount = dashboard.ReviewCount;
        EventCount = dashboard.EventCount;
        FeaturedWines = dashboard.FeaturedWines;
    }
}
