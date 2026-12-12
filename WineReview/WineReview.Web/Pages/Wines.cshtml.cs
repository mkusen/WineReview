using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WineReview.Web.Data;
using WineReview.Web.Models;

namespace WineReview.Web.Pages;

[Authorize]
public sealed class WinesModel(AppDataStore store) : PageModel
{
    [BindProperty]
    public WineInput Input { get; set; } = new();

    public IReadOnlyList<Wine> Wines { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadWinesAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadWinesAsync();
            return Page();
        }

        await store.UpdateAsync(data =>
        {
            data.Wines.Add(new Wine
            {
                Id = data.Wines.Count == 0 ? 1 : data.Wines.Max(wine => wine.Id) + 1,
                WineName = Input.WineName.Trim(),
                Maker = Input.Maker.Trim(),
                YearOfHarvest = Input.YearOfHarvest.Trim(),
                Price = Input.Price
            });
            return true;
        });

        TempData["Notice"] = "Vino je dodano u katalog.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await store.UpdateAsync(data =>
        {
            data.Wines.RemoveAll(wine => wine.Id == id);
            data.Tastings.RemoveAll(tasting => tasting.WineId == id);
            return true;
        });

        TempData["Notice"] = "Vino i povezane recenzije su obrisani.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadWinesAsync();
            return Page();
        }

        var updated = await store.UpdateAsync(data =>
        {
            var wine = data.Wines.FirstOrDefault(item => item.Id == Input.Id);
            if (wine is null)
            {
                return false;
            }

            wine.WineName = Input.WineName.Trim();
            wine.Maker = Input.Maker.Trim();
            wine.YearOfHarvest = Input.YearOfHarvest.Trim();
            wine.Price = Input.Price;
            return true;
        });

        TempData["Notice"] = updated ? "Podaci o vinu su ažurirani." : "Vino nije pronađeno.";
        return RedirectToPage();
    }

    private async Task LoadWinesAsync()
    {
        Wines = await store.ReadAsync(data => data.Wines
            .OrderBy(wine => wine.Maker)
            .ThenBy(wine => wine.WineName)
            .ToArray());
    }

    public sealed class WineInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Unesite naziv vina.")]
        [StringLength(100)]
        public string WineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite naziv vinarije.")]
        [StringLength(100)]
        public string Maker { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite godinu berbe.")]
        [RegularExpression(@"^(18|19|20|21)\d{2}$", ErrorMessage = "Unesite valjanu godinu.")]
        public string YearOfHarvest { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Cijena mora biti veća od nule.")]
        public decimal Price { get; set; }
    }
}
