using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinpeEmpresarial.Business;
using SinpeEmpresarial.Models;

namespace SinpeEmpresarial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class SinpeController : Controller
    {
        private readonly SinpeBusiness _sinpeBusiness;

        public SinpeController(SinpeBusiness sinpeBusiness)
        {
            _sinpeBusiness = sinpeBusiness;
        }

        public IActionResult Index()
        {
            var lista = _sinpeBusiness.ObtenerSinpes();
            return View(lista);
        }

        public IActionResult Create()
        {
            return View(new Sinpe());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Sinpe sinpe)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(sinpe);

                _sinpeBusiness.RegistrarSinpe(sinpe);

                TempData["MensajeExito"] = "Pago SINPE registrado correctamente";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorSistema"] = ex.Message;
                return View(sinpe);
            }
        }
    }
}