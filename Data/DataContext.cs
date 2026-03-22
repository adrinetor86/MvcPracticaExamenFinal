using Microsoft.EntityFrameworkCore;
using MvcPracticaExamenFinal.Models;

namespace MvcPracticaExamenFinal.Data;

public class DataContext :DbContext
{
    
    public DataContext(DbContextOptions<DataContext>options):base(options){}
    
   public DbSet<Cubo> Cubos { get; set; }
    
   public DbSet<Compra> Compras { get; set; }
   public DbSet<Usuario> Usuarios { get; set; }
}