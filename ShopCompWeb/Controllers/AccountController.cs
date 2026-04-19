using Microsoft.AspNetCore.Mvc;
using ShopCompWeb.Filters;
using ShopCompWeb.Infrastructure;
using ShopCompWeb.Models;
using ShopCompWeb.Services;

namespace ShopCompWeb.Controllers;

public class AccountController : Controller
{
    private readonly AuthService _auth;

    public AccountController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _auth.ValidateCredentialsAsync(model.Login, model.Password, ct);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль, либо учётная запись отключена.");
            return View(model);
        }

        HttpContext.Session.SetInt32(SessionKeys.UserId, user.Id);
        HttpContext.Session.SetString(SessionKeys.Login, user.Login);
        HttpContext.Session.SetString(SessionKeys.Role, user.Role);
        HttpContext.Session.SetString(SessionKeys.FullName, user.FullName);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    [RequireLogin]
    [HttpGet]
    public IActionResult Profile()
    {
        return View();
    }
}
