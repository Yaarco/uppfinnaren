using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Data;

namespace Uppfinnaren.Controllers;

public class CreationsController : Controller
{
    private readonly ICreationRepository _repository;

    public CreationsController(ICreationRepository repository)
    {
        _repository = repository;
    }

    // Visar alla alster
    public IActionResult Index()
    {
        var creations = _repository.GetAll();
        return View(creations);
    }

    // Visar ett enskilt alster
    public IActionResult Details(int id)
    {
        var creation = _repository.GetById(id);
        if (creation == null)
        {
            return NotFound();
        }
        return View(creation);
    }
}
