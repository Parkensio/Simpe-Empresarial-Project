using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
[Authorize(Roles = "Administrador")]
public class ConfiguracionController : Controller
{
    public IActionResult Index()
    {
        var tema = Request.Cookies["theme"];

        ViewBag.DarkMode = tema == "dark";

        return View();
    }
}