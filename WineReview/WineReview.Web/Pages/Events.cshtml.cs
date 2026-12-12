using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WineReview.Web.Data;
using WineReview.Web.Models;

namespace WineReview.Web.Pages;

[Authorize]
public sealed class EventsModel(AppDataStore store) : PageModel
{
    [BindProperty]
    public EventInput Input { get; set; } = new();

    public IReadOnlyList<EventPlace> Events { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadEventsAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadEventsAsync();
            return Page();
        }

        await store.UpdateAsync(data =>
        {
            data.Events.Add(ToEvent(data, null));
            return true;
        });

        TempData["Notice"] = "Događaj je dodan.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadEventsAsync();
            return Page();
        }

        var updated = await store.UpdateAsync(data =>
        {
            var existing = data.Events.FirstOrDefault(item => item.Id == Input.Id);
            if (existing is null)
            {
                return false;
            }

            CopyInput(existing);
            return true;
        });

        TempData["Notice"] = updated ? "Događaj je ažuriran." : "Događaj nije pronađen.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await store.UpdateAsync(data =>
        {
            data.Events.RemoveAll(item => item.Id == id);
            data.Tastings.RemoveAll(item => item.EventPlaceId == id);
            return true;
        });

        TempData["Notice"] = "Događaj i povezane recenzije su obrisani.";
        return RedirectToPage();
    }

    private async Task LoadEventsAsync()
    {
        Events = await store.ReadAsync(data => data.Events
            .OrderBy(item => item.EventDate ?? DateTime.MaxValue)
            .ThenBy(item => item.City)
            .ToArray());
    }

    private EventPlace ToEvent(WineReviewData data, EventPlace? existing)
    {
        var result = existing ?? new EventPlace
        {
            Id = data.Events.Count == 0 ? 1 : data.Events.Max(item => item.Id) + 1
        };
        CopyInput(result);
        return result;
    }

    private void CopyInput(EventPlace item)
    {
        item.EventName = Input.EventName.Trim();
        item.PlaceName = Input.PlaceName.Trim();
        item.City = Input.City.Trim();
        item.Country = Input.Country.Trim();
        item.EventDate = Input.EventDate;
    }

    public sealed class EventInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Unesite naziv događaja.")]
        [StringLength(120)]
        public string EventName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite naziv mjesta.")]
        [StringLength(120)]
        public string PlaceName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite grad.")]
        [StringLength(80)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite državu.")]
        [StringLength(80)]
        public string Country { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? EventDate { get; set; }
    }
}
