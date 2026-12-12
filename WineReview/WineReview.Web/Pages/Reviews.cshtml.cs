using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WineReview.Web.Data;
using WineReview.Web.Models;

namespace WineReview.Web.Pages;

[Authorize]
public sealed class ReviewsModel(AppDataStore store) : PageModel
{
    [BindProperty]
    public ReviewInput Input { get; set; } = new();

    public IReadOnlyList<ReviewItem> Reviews { get; private set; } = [];
    public IReadOnlyList<Wine> Wines { get; private set; } = [];
    public IReadOnlyList<EventPlace> Events { get; private set; } = [];
    public int CurrentReviewerId { get; private set; }

    public async Task OnGetAsync()
    {
        await LoadPageDataAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadPageDataAsync();
            return Page();
        }

        if (!TryGetReviewerId(out var reviewerId))
        {
            return Challenge();
        }

        var created = await store.UpdateAsync(data =>
        {
            var wine = data.Wines.FirstOrDefault(item => item.Id == Input.WineId);
            var place = data.Events.FirstOrDefault(item => item.Id == Input.EventPlaceId);
            if (wine is null || place is null)
            {
                return false;
            }

            data.Tastings.Add(new Tasting
            {
                Id = data.Tastings.Count == 0 ? 1 : data.Tastings.Max(item => item.Id) + 1,
                ReviewerId = reviewerId,
                WineId = wine.Id,
                EventPlaceId = place.Id,
                Rating = Input.Rating,
                Review = Input.Review.Trim(),
                EventDate = place.EventDate?.ToUniversalTime() ?? DateTime.UtcNow
            });
            return true;
        });

        if (!created)
        {
            ModelState.AddModelError(string.Empty, "Odabrano vino ili događaj više ne postoji.");
            await LoadPageDataAsync();
            return Page();
        }

        TempData["Notice"] = "Recenzija je objavljena.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadPageDataAsync();
            return Page();
        }

        if (!TryGetReviewerId(out var reviewerId))
        {
            return Challenge();
        }

        var updated = await store.UpdateAsync(data =>
        {
            var review = data.Tastings.FirstOrDefault(item =>
                item.Id == Input.Id && item.ReviewerId == reviewerId);
            if (review is null)
            {
                return false;
            }

            review.Rating = Input.Rating;
            review.Review = Input.Review.Trim();
            return true;
        });

        TempData["Notice"] = updated ? "Recenzija je ažurirana." : "Recenzija nije pronađena.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!TryGetReviewerId(out var reviewerId))
        {
            return Challenge();
        }

        var deleted = await store.UpdateAsync(data =>
            data.Tastings.RemoveAll(item => item.Id == id && item.ReviewerId == reviewerId) > 0);

        TempData["Notice"] = deleted ? "Recenzija je obrisana." : "Recenzija nije pronađena.";
        return RedirectToPage();
    }

    private bool TryGetReviewerId(out int reviewerId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out reviewerId);
    }

    private async Task LoadPageDataAsync()
    {
        TryGetReviewerId(out var reviewerId);
        CurrentReviewerId = reviewerId;
        var pageData = await store.ReadAsync(data =>
        {
            var reviewers = data.Reviewers.ToDictionary(item => item.Id);
            var wines = data.Wines.ToDictionary(item => item.Id);
            var events = data.Events.ToDictionary(item => item.Id);
            var reviews = data.Tastings
                .OrderByDescending(item => item.EventDate)
                .Select(item => new ReviewItem
                {
                    Id = item.Id,
                    ReviewerId = item.ReviewerId,
                    ReviewerName = reviewers.TryGetValue(item.ReviewerId, out var reviewer)
                        ? $"{reviewer.FirstName} {reviewer.LastName}"
                        : "Korisnik",
                    WineName = wines.TryGetValue(item.WineId, out var wine) ? wine.WineName : "Obrisano vino",
                    WineMaker = wines.TryGetValue(item.WineId, out wine) ? wine.Maker : string.Empty,
                    WineYear = wines.TryGetValue(item.WineId, out wine) ? wine.YearOfHarvest : string.Empty,
                    EventName = events.TryGetValue(item.EventPlaceId, out var place) ? place.EventName : "Obrisan događaj",
                    EventCity = events.TryGetValue(item.EventPlaceId, out place) ? place.City : string.Empty,
                    Rating = item.Rating,
                    Review = item.Review,
                    EventDate = item.EventDate
                })
                .ToArray();

            return new
            {
                Reviews = reviews,
                Wines = data.Wines.OrderBy(item => item.Maker).ThenBy(item => item.WineName).ToArray(),
                Events = data.Events.OrderBy(item => item.EventName).ToArray()
            };
        });

        Reviews = pageData.Reviews;
        Wines = pageData.Wines;
        Events = pageData.Events;
    }

    public sealed class ReviewInput
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Odaberite vino.")]
        public int WineId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Odaberite događaj.")]
        public int EventPlaceId { get; set; }

        [Range(1, 5, ErrorMessage = "Ocjena mora biti od 1 do 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Napišite recenziju.")]
        [StringLength(2000, MinimumLength = 3, ErrorMessage = "Recenzija treba imati od 3 do 2000 znakova.")]
        public string Review { get; set; } = string.Empty;
    }

    public sealed class ReviewItem
    {
        public int Id { get; set; }
        public int ReviewerId { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string WineName { get; set; } = string.Empty;
        public string WineMaker { get; set; } = string.Empty;
        public string WineYear { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public string EventCity { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Review { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
    }
}
