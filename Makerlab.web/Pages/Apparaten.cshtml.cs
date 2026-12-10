using Makerlab.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Makerlab.Web.Pages;

public class ApparatenModel : PageModel
{
    private readonly MakerlabDbContext _context;

    public ApparatenModel(MakerlabDbContext context)
    {
        _context = context;
    }

    public List<Apparaat> Apparaten { get; set; } = new();

    [BindProperty]
    public Apparaat NieuwApparaat { get; set; } = new();

    public async Task OnGetAsync()
    {
        Apparaten = await _context.Apparaten
            .OrderBy(a => a.Naam)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(NieuwApparaat.Naam))
        {
            ModelState.AddModelError("NieuwApparaat.Naam", "Vul een naam in.");
            await OnGetAsync();
            return Page();
        }

        _context.Apparaten.Add(NieuwApparaat);
        await _context.SaveChangesAsync();

        return RedirectToPage();
    }
}
