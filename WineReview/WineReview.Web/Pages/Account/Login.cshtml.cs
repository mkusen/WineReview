using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WineReview.Web.Data;
using WineReview.Web.Models;

namespace WineReview.Web.Pages.Account;

public sealed class LoginModel(
    AppDataStore store,
    IPasswordHasher<Reviewer> passwordHasher) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Email.Trim();
        var reviewer = await store.ReadAsync(data => data.Reviewers.FirstOrDefault(item =>
            item.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));

        if (reviewer is null ||
            passwordHasher.VerifyHashedPassword(reviewer, reviewer.PasswordHash, Input.Password) ==
            PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "E-mail ili lozinka nisu ispravni.");
            return Page();
        }

        await SignInAsync(reviewer);
        return Url.IsLocalUrl(ReturnUrl)
            ? LocalRedirect(ReturnUrl!)
            : RedirectToPage("/Index");
    }

    private async Task SignInAsync(Reviewer reviewer)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, reviewer.Id.ToString()),
            new Claim(ClaimTypes.Name, $"{reviewer.FirstName} {reviewer.LastName}"),
            new Claim(ClaimTypes.Email, reviewer.Email)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }

    public sealed class LoginInput
    {
        [Required(ErrorMessage = "Unesite e-mail.")]
        [EmailAddress(ErrorMessage = "Unesite valjanu e-mail adresu.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite lozinku.")]
        public string Password { get; set; } = string.Empty;
    }
}
