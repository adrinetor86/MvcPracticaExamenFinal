using Microsoft.AspNetCore.Mvc;

namespace MvcPracticaExamenFinal.Controllers;

public class CompraController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}