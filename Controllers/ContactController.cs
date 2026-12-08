using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        // Statisk information tills vidare
        var contact = new ContactInfo
        {
            Name = "Malte Spånberg",
            Email = "malte@spanverkstaden.se",
            Phone = "070-123 45 67",
            Street = "Hyvelgatan 3",
            City = "123 45 Lillby",
            OpeningHours = "Lördagar 10-15, eller enligt överenskommelse"
        };

        return View(contact);
    }
}
