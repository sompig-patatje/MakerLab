using Microsoft.EntityFrameworkCore;

namespace Makerlab.Web.Data;

public class MakerlabDbContext : DbContext
{
    public MakerlabDbContext(DbContextOptions<MakerlabDbContext> options) : base(options)
    {
    }

    public DbSet<Apparaat> Apparaten => Set<Apparaat>();
}

public class Apparaat
{
    public int Id { get; set; }
    public string Naam { get; set; } = string.Empty;
    public string Locatie { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = "Beschikbaar";
}
