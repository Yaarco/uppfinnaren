using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Data;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

public class CreationsController : Controller
{
    private readonly ICreationRepository _creations;
    private readonly ICategoryRepository _categories;

    public CreationsController(ICreationRepository creations, ICategoryRepository categories)
    {
        _creations = creations;
        _categories = categories;
    }

    // Visar alla alster
    public IActionResult Index()
    {
        var model = new GalleryViewModel
        {
            Title = "Galleri",
            Description = "Här är några av mina skapelser genom åren.",
            Categories = _categories.GetAll(),
            Creations = _creations.GetAll()
        };
        return View(model);
    }

    // Visar alla alster i en kategori, t.ex. /Creations/Category/2
    public IActionResult Category(int id)
    {
        var category = _categories.GetById(id);
        if (category == null)
        {
            return NotFound();
        }

        var model = new GalleryViewModel
        {
            Title = category.Name,
            Description = category.Description,
            Categories = _categories.GetAll(),
            Creations = _creations.GetByCategory(id)
        };

        // Samma vy som för alla alster
        return View("Index", model);
    }

    // Visar ett enskilt alster
    public IActionResult Details(int id)
    {
        var creation = _creations.GetById(id);
        if (creation == null)
        {
            return NotFound();
        }
        return View(creation);
    }
}
