using Microsoft.AspNetCore.Mvc;
using MvcPracticaExamenFinal.Models;
using MvcPracticaExamenFinal.Repositories;

namespace MvcPracticaExamenFinal.ViewComponents;

public class MenuCubosViewComponent :ViewComponent
{
    private RepositoryCubos _repo;
    
    
    public MenuCubosViewComponent(RepositoryCubos repo)
    {
        _repo = repo;
    }
    
    
    public async Task<IViewComponentResult> InvokeAsync()
    {
        List<Cubo> cubos = await _repo.GetCubosAsync();
        return View(cubos);
    }
    
}