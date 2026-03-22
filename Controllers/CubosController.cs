using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcPracticaExamenFinal.Models;
using MvcPracticaExamenFinal.Repositories;

namespace MvcPracticaExamenFinal.Controllers;

public class CubosController : Controller
{

    private RepositoryCubos _repoCubos;
    private IMemoryCache _memoryCache;
    
    public CubosController(RepositoryCubos repoCubos, IMemoryCache memoryCache)
    {
        _repoCubos = repoCubos;
        _memoryCache= memoryCache;
    }
    
    public async Task<IActionResult> Index()
    {
        List<Cubo> cubos = await _repoCubos.GetCubosAsync();
        return View(cubos);
    }
    
    
    public async  Task<IActionResult> Details(int idCubo)
    {
        Cubo cubo = await this._repoCubos.FindCuboAsync(idCubo);
        
        return View(cubo);
                
    }
    
    public async Task<IActionResult> MarcarFavorito(int? idCubo)
    {
        if (idCubo == null)
        {
            return RedirectToAction("Index"); 
        }
    
        List<Cubo> modelFavoritos = _memoryCache.Get<List<Cubo>>("FAVORITOS") ?? new List<Cubo>();
    
        Cubo modelExistente = modelFavoritos.Find(z => z != null && z.IdCubo == idCubo.Value);
    
        if (modelExistente != null)
        {
    
            modelFavoritos.Remove(modelExistente);
    
            if (modelFavoritos.Count == 0)
            {
                _memoryCache.Remove("FAVORITOS");
            } 
            else
            {
                _memoryCache.Set("FAVORITOS", modelFavoritos);
            }
        }
        else
        {
            // EL CUBO NO ES FAVORITO -> LO AÑADIMOS
            Cubo modelFav = await _repoCubos.FindCuboAsync(idCubo.Value);
    
            // Validamos que el cubo exista en BD para no añadir nulos a la lista
            if (modelFav != null) 
            {
                modelFavoritos.Add(modelFav);
                _memoryCache.Set("FAVORITOS", modelFavoritos);
            }
        }
    
        return RedirectToAction("Index");
    }
}