using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SinpeEmpresarial.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinpeEmpresarial.Business;
using SinpeEmpresarial.Models;
using System.Text.Json;

namespace SinpeEmpresarial.Controllers
{
    [Authorize(Roles = "Cajero")]
    public class CajasController : Controller
    {
        private readonly CajasBusiness _cajasBusiness;
        private readonly BitacoraBusiness _bitacoraBusiness;
        private readonly AppDbContext _context;

        public CajasController(CajasBusiness cajasBusiness, BitacoraBusiness bitacoraBusiness, AppDbContext context)
        {
            _cajasBusiness = cajasBusiness;
            _bitacoraBusiness = bitacoraBusiness;
            _context = context;
        }

        //public IActionResult Index(int idComercio)
        //{
        //    if (idComercio == 0)
        //        return RedirectToAction("Index", "Comercio");

        //    var cajas = _cajasBusiness.GetCajasPorComercio(idComercio);
        //    ViewBag.IdComercio = idComercio;

        //    return View(cajas);
        //}

        public async Task<IActionResult> Index(int idComercio)
        {
            // Si no viene idComercio, lo buscamos automáticamente por el cajero logueado
            if (idComercio == 0)
            {
                var email = User.FindFirstValue(ClaimTypes.Email);

                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.CorreoElectronico == email);

                if (usuario == null)
                    return RedirectToAction("Index", "Home");

                idComercio = usuario.IdComercio;
            }

            var cajas = _cajasBusiness.GetCajasPorComercio(idComercio);
            ViewBag.IdComercio = idComercio;

            return View(cajas);
        }

        public IActionResult Create(int idComercio)
        {
            if (idComercio == 0)
                return RedirectToAction("Index", "Comercio");

            return View(new Cajas
            {
                IdComercio = idComercio
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cajas caja)
        {
            try
            {
                if (caja.IdComercio == 0)
                {
                    ModelState.AddModelError("", "El comercio es inválido.");
                    return View(caja);
                }

                if (!ModelState.IsValid)
                {
                    return View(caja);
                }

                var telefonoExistente = _cajasBusiness.GetCajaByTelefono(caja.TelefonoSINPE);

                if (telefonoExistente != null && telefonoExistente.Estado)
                {
                    ModelState.AddModelError("TelefonoSINPE", "Ya existe una caja activa con ese teléfono.");
                    return View(caja);
                }

                var nombreExistente = _cajasBusiness.GetCajaByNombre(caja.IdComercio, caja.Nombre);

                if (nombreExistente != null)
                {
                    ModelState.AddModelError("Nombre", "Ya existe una caja con ese nombre en este comercio.");
                    return View(caja);
                }

                caja.Estado = true;
                caja.FechaDeRegistro = DateTime.Now;

                _cajasBusiness.AddCaja(caja);

                _bitacoraBusiness.RegistrarEvento(
                    "Cajas",
                    "Registrar",
                    "Se registró una nueva caja",
                    null,
                    caja
                );

                TempData["MensajeExito"] = "Caja creada correctamente";

                return RedirectToAction(nameof(Index), new { idComercio = caja.IdComercio });
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Cajas",
                    "Error",
                    "Error al crear caja",
                    null,
                    caja,
                    ex.ToString()
                );

                ModelState.AddModelError("", "Error inesperado al crear la caja.");
                return View(caja);
            }
        }

        public IActionResult Edit(int id)
        {
            var caja = _cajasBusiness.GetCaja(id);
            if (caja == null) return NotFound();

            return View(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Cajas caja)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(caja);

                var antes = _cajasBusiness.GetCaja(caja.IdCaja);

                var antesClonado = JsonSerializer.Deserialize<Cajas>(
                    JsonSerializer.Serialize(antes)
                );

                caja.FechaDeModificacion = DateTime.Now;

                _cajasBusiness.UpdateCaja(caja);

                _bitacoraBusiness.RegistrarEvento(
                    "Cajas",
                    "Editar",
                    "Se modificó una caja",
                    antesClonado,
                    caja
                );

                return RedirectToAction(nameof(Index), new { idComercio = caja.IdComercio });
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Cajas",
                    "Error",
                    "Error al editar caja",
                    null,
                    caja,
                    ex.ToString()
                );

                ModelState.AddModelError("", "Error inesperado al editar.");
                return View(caja);
            }
        }
    }
}