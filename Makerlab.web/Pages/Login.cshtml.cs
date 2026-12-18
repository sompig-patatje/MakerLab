using Makerlab.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Makerlab.Web.Pages;

public class LoginModel : PageModel
{
    private readonly MakerlabDbContext _context;

    public LoginModel(MakerlabDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string Wachtwoord { get; set; } = string.Empty;

    public string? Foutmelding { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Wachtwoord))
        {
            Foutmelding = "Vul je e-mailadres en wachtwoord in.";
            return Page();
        }

        var gebruiker = await _context.Gebruikers
            .FirstOrDefaultAsync(g => g.Email == Email && g.Wachtwoord == Wachtwoord);

        if (gebruiker == null)
        {
            Foutmelding = "Onjuist e-mailadres of wachtwoord.";
            return Page();
        }

        // Gelukt: stuur door naar de Apparaten-pagina
        return RedirectToPage("/Apparaten", new { gebruiker = gebruiker.Naam });
    }
}
