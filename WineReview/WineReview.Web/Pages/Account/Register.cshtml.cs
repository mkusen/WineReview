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

public sealed class RegisterModel(
    AppDataStore store,
    IPasswordHasher<Reviewer> passwordHasher) : PageModel
{
    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Email.Trim();
        var reviewer = new Reviewer
        {
            Email = email,
            FirstName = Input.FirstName.Trim(),
            LastName = Input.LastName.Trim()
        };
        reviewer.PasswordHash = passwordHasher.HashPassword(reviewer, Input.Password);

        var created = await store.UpdateAsync(data =>
        {
            if (data.Reviewers.Any(item =>
                    item.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            reviewer.Id = data.Reviewers.Count == 0 ? 1 : data.Reviewers.Max(item => item.Id) + 1;
            data.Reviewers.Add(reviewer);
            return true;
        });

        if (!created)
        {
            ModelState.AddModelError(nameof(Input.Email), "Račun s tom e-mail adresom već postoji.");
            return Page();
        }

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

        return RedirectToPage("/Index");
    }

    public sealed class RegisterInput
    {
        [Required(ErrorMessage = "Unesite ime.")]
        [StringLength(60, MinimumLength = 1)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite prezime.")]
        [StringLength(60, MinimumLength = 1)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite e-mail.")]
        [EmailAddress(ErrorMessage = "Unesite valjanu e-mail adresu.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite lozinku.")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "Lozinka mora imati najmanje 10 znakova.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrdite lozinku.")]
        [Compare(nameof(Password), ErrorMessage = "Lozinke se ne podudaraju.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
