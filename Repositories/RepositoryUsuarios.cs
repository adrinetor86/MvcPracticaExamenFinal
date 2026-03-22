using Microsoft.EntityFrameworkCore;
using MvcPracticaExamenFinal.Data;
using MvcPracticaExamenFinal.Helpers;
using MvcPracticaExamenFinal.Models;

namespace MvcPracticaExamenFinal.Repositories;

public class RepositoryUsuarios
{
    
    private DataContext _context;


    public RepositoryUsuarios(DataContext context)
    {
        _context = context;
    }
    
    public async Task<Usuario> LogInUsuarioAsync(string email, string password)
    {
        var consulta= from datos in _context.Usuarios
            where datos.Email == email
            select datos;

        Usuario user = await consulta.FirstOrDefaultAsync();
        if (user == null)
        {
            return null;
        }
        else
        {
            //NECESITAMOS EL SALT DEL USUARIO
            string salt= user.Salt;
            //CIFRAMOS EL PASSWORD CON SU SALT A NIVEL DE BYTE[]
            byte[] temp=HelperTools.EncryptPassword(password, salt);
            //RECUPERAMOS LOS BYTES[] DEL PASSWORD DE LA BBDD

            byte[] passBytes = user.Password;
            
            bool response= HelperTools.CompareArrays(temp, passBytes);
            if (response == true)
            {
                return user;
            }
            else
            {
                return null;
            }
        }
    }
    
    
    public async Task RegisterUserAsync(string nombre,string email,string imagen,string password)
    {
        Usuario user = new Usuario();
        
        user.Nombre = nombre;
        user.Email = email;
        user.Imagen = imagen;
        user.Salt = HelperTools.GenerateSalt();
        user.Password=HelperTools.EncryptPassword(password, user.Salt);
        
        await _context.Usuarios.AddAsync(user);
        await _context.SaveChangesAsync();
        
    }
}