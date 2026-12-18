namespace Makerlab.Web.Data;

public class Gebruiker
{
    public int Id { get; set; }
    public string Naam { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Wachtwoord { get; set; } = string.Empty;
    public string Rol { get; set; } = "Student";
}
