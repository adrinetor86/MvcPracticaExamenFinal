using Microsoft.EntityFrameworkCore;
using MvcPracticaExamenFinal.Data;
using MvcPracticaExamenFinal.Filters;
using MvcPracticaExamenFinal.Models;

namespace MvcPracticaExamenFinal.Repositories;

public class RepositoryCompras
{
    private DataContext _context;
    
    public RepositoryCompras(DataContext context)
    {
        _context = context;
    }
    
    
    [AuthorizeUsuarios]
    public async Task RealizarPedidoAsync(int id_cubo, int cantidad ,int precio)
    {

        int nuevoId = _context.Compras.Any() ? _context.Compras.Max(x => x.IdCompra) + 1 : 1;

        Compra compra = new Compra();
        compra.IdCompra = nuevoId;
        compra.IdCubo = id_cubo;
        compra.Cantidad = cantidad;
        compra.Precio = precio;
        compra.FechaPedido = DateTime.Now;
        

        await _context.AddAsync(compra);

        await _context.SaveChangesAsync();
    }   
    
    
    public async Task<List<Compra>> VerPedidosAsync()
    {

        var consulta= from datos in _context.Compras
            select datos;
       
        return await consulta.ToListAsync();
    }
    
}