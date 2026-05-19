using Microsoft.AspNetCore.Mvc;
using SinpeEmpresarial.Models;
using System.Diagnostics;

namespace SinpeEmpresarial.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            try
            {
                return View();
            }
            catch (Exception)
            {
                TempData["ErrorSistema"] = "Error al cargar la página principal";
                return RedirectToAction(nameof(Error));
            }
        }

        public IActionResult Privacy()
        {
            try
            {
                return View();
            }
            catch (Exception)
            {
                TempData["ErrorSistema"] = "Error al cargar la página de privacidad";
                return RedirectToAction(nameof(Error));
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            try
            {
                return View(new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                });
            }
            catch
            {
                return Content("Ocurrió un error inesperado en el sistema.");
            }
        }
    }
}