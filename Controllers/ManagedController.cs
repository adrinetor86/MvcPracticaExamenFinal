using System.Security.Claims;
using McvCoreUtilidades.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MvcPracticaExamenFinal.Filters;
using MvcPracticaExamenFinal.Models;
using MvcPracticaExamenFinal.Repositories;

namespace MvcPracticaExamenFinal.Controllers;

public class ManagedController : Controller
{

    private RepositoryUsuarios _repoUsuarios;
    
    public ManagedController(RepositoryUsuarios repoUsuarios)
    {
        _repoUsuarios = repoUsuarios;
    }
    public IActionResult Login()
    {
        return View();
    }
    
    [AuthorizeUsuarios]
    public IActionResult Profile()
    {
        int idUser=ClaimsExtensions.GetUserId(User);
        
        return View(idUser);
    }
    
  [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
   
        Usuario usuario=await _repoUsuarios.LogInUsuarioAsync(username,password);
        
        if (usuario != null)
        {
            ClaimsIdentity identity = new ClaimsIdentity(
                CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
            
            
            Claim claimName=new Claim(ClaimTypes.Name,username);
            identity.AddClaim(claimName);
            Claim claimId = new Claim(ClaimTypes.NameIdentifier,usuario.IdUsuario.ToString());
            identity.AddClaim(claimId);

            Claim claimEmail = new Claim(ClaimTypes.Email, usuario.Email);
            identity.AddClaim(claimEmail);
            Claim claimNombre = new Claim("Nombre",usuario.Nombre.ToString());
            identity.AddClaim(claimNombre);
            
            //COMO POR AHORA NO VOY A UTILIZAR ROLES NO LO INDICAMOS
            ClaimsPrincipal userPrincipal= new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, userPrincipal);
            
            string contoller= TempData["controller"].ToString();
            string action= TempData["action"].ToString();
            
            
            if (TempData["id"] != null)
            {
                string id = TempData["id"].ToString();
                return RedirectToAction(action, contoller,new{id=id});
            }
                return RedirectToAction(action, contoller);
                
                
        }
        else
        {
            ViewData["MENSAJE"]="Credenciales incorrectas";
            return View();
        }
        
    }
    
    
    public IActionResult Register()
    {
        return View();
    }  
    
    
    [HttpPost]
    public async  Task<IActionResult> Register
        (string nombre, string email, string imagen,string password)
    {
        await _repoUsuarios.RegisterUserAsync(nombre, email, imagen, password);
        ViewData["MENSAJE"] = "Usuario en el sistema!!";
        
        return View();
    } 

    
    
    public async Task<IActionResult> LogOut()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

}
