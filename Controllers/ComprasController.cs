using McvCoreUtilidades.Extensions;
using Microsoft.AspNetCore.Mvc;
using MvcPracticaExamenFinal.Filters;
using MvcPracticaExamenFinal.Models;
using MvcPracticaExamenFinal.Repositories;

namespace MvcPracticaExamenFinal.Controllers;

public class ComprasController : Controller
{
    private RepositoryCubos _repoCubos;

    public RepositoryCompras _repoCompras;
    
    public ComprasController(RepositoryCubos repoCubos, RepositoryCompras repoCompras)
    {
        _repoCubos = repoCubos;
        _repoCompras = repoCompras;
    }
    public IActionResult AlmacenarCarrito(int? idCubo)
    {

        List<int> idsCubosCarrito;
        if (idCubo != null)
        {
        
            if (HttpContext.Session.GetObject<List<int>>("CARRITO") != null)
            {
                //RECUPERAMOS LA COLECCION
                idsCubosCarrito = HttpContext.Session.GetObject<List<int>>("CARRITO");
            }
            else
            {
                //CREAMOS LA COLECCION
                idsCubosCarrito = new List<int>();
                
            }
            
            idsCubosCarrito.Add(idCubo.Value);
            HttpContext.Session.SetObject("CARRITO", idsCubosCarrito);
        }

        return RedirectToAction("Index","Cubos");
    }
    
   [AuthorizeUsuarios] 
    public async Task<IActionResult> Comprar()
    {
        List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("CARRITO");
        
        if (idsCubos != null)
        {
            List<Cubo> cubos=await _repoCubos.GetCubosCarrito(idsCubos);

            try
            {
                foreach (var cubo in cubos)
                {
                    await _repoCompras.RealizarPedidoAsync(cubo.IdCubo, 1, cubo.Precio);
                }
                
                HttpContext.Session.Remove("CARRITO");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        return RedirectToAction("Index","Cubos");
    }
    
    public async Task<IActionResult> Carrito()
    {

        List<int> idsCarrito =  HttpContext.Session.GetObject<List<int>>("CARRITO");
        List<Cubo> cubos;
        
        if (idsCarrito != null)
        {
            cubos= await _repoCubos.GetCubosCarrito(idsCarrito);
        }
        else
        {
            cubos = new List<Cubo>();
        }
  
        return View(cubos);
    }  
    
    // public async Task<IActionResult> Pedidos()
    // {
    //
    //     List<Compra> compras = await _repoCompras.VerPedidosAsync();
    //     return View(compras);
    // }
}