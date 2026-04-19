using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShopCompWeb.Infrastructure;

namespace ShopCompWeb.Filters;

public sealed class RequireManagerAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.Session.GetInt32(SessionKeys.UserId) is null)
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (context.HttpContext.Session.GetString(SessionKeys.Role) != "Менеджер")
        {
            context.Result = new RedirectToActionResult("Index", "Home", null);
        }
    }
}
