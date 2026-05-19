using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinpeEmpresarial.Business;
using SinpeEmpresarial.Models;
using System.Text.Json;

namespace SinpeEmpresarial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ComercioController : Controller
    {
        private readonly ComercioBusiness _comercioBusiness;
        private readonly BitacoraBusiness _bitacoraBusiness;

        public ComercioController(ComercioBusiness comercioBusiness, BitacoraBusiness bitacoraBusiness)
        {
            _comercioBusiness = comercioBusiness;
            _bitacoraBusiness = bitacoraBusiness;
        }

        public IActionResult Index()
        {
            try
            {
                return View(_comercioBusiness.GetAllComercios());
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Error",
                    "Error al cargar los comercios",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar los comercios";
                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult Create()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Error",
                    "Error al cargar formulario de comercio",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar el formulario";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult Create(Comercio comercio)
        {
            try
            {
                var comercioBuscado = _comercioBusiness.GetComercioByIdentificacion(comercio.Identificacion);

                if (comercioBuscado != null)
                {
                    TempData.Clear();
                    TempData["ErrorRegistro"] = "Ya existe un comercio con esa identificación";

                    _bitacoraBusiness.RegistrarEvento(
                        "Comercios",
                        "Error",
                        "Error al registrar comercio: identificación duplicada",
                        null,
                        new { Comercio = comercio.Nombre },
                        "Comercio duplicado"
                    );

                    return RedirectToAction(nameof(Create));
                }

                if (!ModelState.IsValid)
                {
                    return View(comercio);
                }

                comercio.Estado = true;
                comercio.FechaDeRegistro = DateTime.Now;

                _comercioBusiness.AddComercio(comercio);

                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Registrar",
                    "Se registró un nuevo comercio en el sistema",
                    null,
                    new
                    {
                        Comercio = comercio.Nombre,
                        comercio.Identificacion,
                        comercio.TipoDeIdentificacion,
                        comercio.TipoDeComercio,
                        comercio.Telefono,
                        comercio.CorreoElectronico,
                        comercio.Direccion,
                        comercio.FechaDeRegistro,
                        comercio.Estado
                    }
                );

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Error",
                    "Error inesperado al registrar comercio",
                    null,
                    new { Comercio = comercio.Nombre },
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Ocurrió un error al registrar el comercio";
                return RedirectToAction(nameof(Create));
            }
        }

        public IActionResult Details(int id)
        {
            try
            {
                var comercio = _comercioBusiness.GetComercio(id);

                if (comercio == null)
                    return NotFound();

                return View(comercio);
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Error",
                    "Error al cargar detalles de comercio",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar los detalles";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Edit(int id)
        {
            try
            {
                var comercio = _comercioBusiness.GetComercio(id);

                if (comercio == null)
                    return NotFound();

                return View(comercio);
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Error",
                    "Error al cargar comercio para editar",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar el comercio";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult Edit(Comercio comercio)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(comercio);
                }

                var antes = _comercioBusiness.GetComercio(comercio.IdComercio);

                if (antes == null)
                    return NotFound();

                // 🔴 DATOS ANTES (SIN SERIALIZAR)
                var datosAntes = new
                {
                    antes.IdComercio,
                    antes.Nombre,
                    antes.Identificacion,
                    antes.TipoDeComercio,
                    antes.Telefono,
                    antes.CorreoElectronico,
                    antes.Direccion,
                    antes.Estado
                };

                // 🔧 ACTUALIZAS
                comercio.FechaDeModificacion = DateTime.Now;
                _comercioBusiness.UpdateComercio(comercio);

                // 🟢 DATOS DESPUÉS
                var datosDespues = new
                {
                    comercio.IdComercio,
                    comercio.Nombre,
                    comercio.Identificacion,
                    comercio.TipoDeComercio,
                    comercio.Telefono,
                    comercio.CorreoElectronico,
                    comercio.Direccion,
                    comercio.Estado
                };

                // 💾 BITÁCORA CORRECTA
                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Editar",
                    "Se modificaron los datos de un comercio",
                    datosAntes,
                    datosDespues
                );

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Comercios",
                    "Error",
                    "Error inesperado al editar comercio",
                    null,
                    new { Comercio = comercio.Nombre },
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al editar el comercio";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}