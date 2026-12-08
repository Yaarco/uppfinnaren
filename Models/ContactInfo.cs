namespace Uppfinnaren.Models;

// Kontaktuppgifter som visas på kontaktsidan
public class ContactInfo
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string OpeningHours { get; set; } = "";
}
