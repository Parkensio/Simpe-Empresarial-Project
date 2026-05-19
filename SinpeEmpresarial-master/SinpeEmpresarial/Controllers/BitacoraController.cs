using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinpeEmpresarial.Business;

namespace SinpeEmpresarial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class BitacoraController : Controller
    {
        private readonly BitacoraBusiness _bitacoraBusiness;

        public BitacoraController(BitacoraBusiness bitacoraBusiness)
        {
            _bitacoraBusiness = bitacoraBusiness;
        }

        public IActionResult Index(string? tabla)
        {
            try
            {
                var eventos = _bitacoraBusiness.GetAllEventos();

                if (!string.IsNullOrEmpty(tabla))
                {
                    eventos = eventos
                        .Where(e => e.TablaDeEvento == tabla)
                        .ToList();
                }

                return View(eventos);
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Bitacora",
                    "Error",
                    "Error al cargar la bitacora",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Ocurrió un error al cargar la bitácora";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}