using Microsoft.EntityFrameworkCore;
using MvcPracticaExamenFinal.Data;
using MvcPracticaExamenFinal.Models;

namespace MvcPracticaExamenFinal.Repositories;

public class RepositoryCubos
{
    private DataContext _context;
    
    public RepositoryCubos(DataContext context)
    {
        _context = context;
    }
    
    public async Task<List<Cubo>> GetCubosAsync()
    {
     return  await _context.Cubos.ToListAsync();
    }  
    
    public async Task<Cubo> FindCuboAsync(int idCubo)
    {
        
        var consulta = from datos in _context.Cubos
            where datos.IdCubo == idCubo
            select datos;

        return await consulta.FirstOrDefaultAsync();
    }
    
    
    public async Task<List<Cubo>> GetCubosCarrito(List<int> idsCubos)
    {
        var consulta = from datos in _context.Cubos
            where idsCubos.Contains(datos.IdCubo)
            select datos;

        return await consulta.ToListAsync();
    }

}