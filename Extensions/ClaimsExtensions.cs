using System.Security.Claims;

namespace McvCoreUtilidades.Extensions;

public static class ClaimsExtensions
{
    
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userIdClaim, out int userId) ? userId : 0;
    }
        
    public static int GetAerolineaId(this ClaimsPrincipal user)
    {
        var aerolineaIdClaim = user.FindFirstValue("Aerolinea");
        return int.TryParse(aerolineaIdClaim, out int aerolineaId) ? aerolineaId : 0;
    }    
    
    public static string GetName(this ClaimsPrincipal user)
    {
        var nameClaim = user.FindFirstValue("Name");
        return nameClaim;
    }
    
        
    public static bool IsAdmin(this ClaimsPrincipal user)
    {
        return user.IsInRole("Administrador");
    }
    
}