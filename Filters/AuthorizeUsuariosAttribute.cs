using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace MvcPracticaExamenFinal.Filters;

public class AuthorizeUsuariosAttribute :AuthorizeAttribute,IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {

        var user = context.HttpContext.User;
   
        string? controller = context.RouteData.Values["controller"]?.ToString();
        string? action = context.RouteData.Values["action"]?.ToString();
        string? id = context.RouteData.Values["id"]?.ToString();
        
        ITempDataProvider provider=context.HttpContext.RequestServices.GetService<ITempDataProvider>();
        //ESTA CLASE CONTIENE EL TEMPDATA DE NUESTRA APP
        
        var tempData=provider.LoadTempData(context.HttpContext);
        //ALMACENAMOS LA INFORMACION
        
        tempData["controller"] = controller;
        tempData["action"] = action;
        //DEBEMOS PREGUNTAR POR EL ID

        if (id != null)
        {
            tempData["id"]=id.ToString();
        } else
        {
            //ELIMINAMOS LA CLAVE PARA QUE NO SE QUEDE PETICIONES
            tempData.Remove("id");
        }
        
        //REASIGNAMOS EL TEMPDATA PARA NUESTRA APP
        provider.SaveTempData(context.HttpContext, tempData);
        
        if (user.Identity.IsAuthenticated == false)
        {
            context.Result = GetRoute("Managed", "Login");
        }
       
        
    }
    
    //EN ALGUN MOMENTO TENDREMOS MAS REDIRECCIONES QUE SOLO A LOGIN,
    //POR LO QUE CREAMOS UN METODO PARA REDIRECCIONAR

    private RedirectToRouteResult GetRoute(string controller, string action)
    {
        RouteValueDictionary ruta =
            new RouteValueDictionary(new
            {
                Controller = controller,
                Action = action
            });
        RedirectToRouteResult result = new RedirectToRouteResult(ruta);
        return result;
    }
}