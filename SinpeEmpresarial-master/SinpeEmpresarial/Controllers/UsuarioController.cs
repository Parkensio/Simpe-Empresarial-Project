using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinpeEmpresarial.Business;
using SinpeEmpresarial.Models;
using SinpeEmpresarial.Repositories;
using System.Text.Json;

namespace SinpeEmpresarial.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {
        private readonly UsuarioBusiness _usuarioBusiness;
        private readonly BitacoraBusiness _bitacoraBusiness;
        private readonly IComercioRepository _comercioRepository;

        public UsuarioController(
            UsuarioBusiness usuarioBusiness,
            BitacoraBusiness bitacoraBusiness,
            IComercioRepository comercioRepository)
        {
            _usuarioBusiness = usuarioBusiness;
            _bitacoraBusiness = bitacoraBusiness;
            _comercioRepository = comercioRepository;
        }

        public IActionResult Index()
        {
            try
            {
                return View(_usuarioBusiness.GetAllUsuarios());
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Error",
                    "Error al cargar los usuarios",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar los usuarios";
                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult Create()
        {
            try
            {
                ViewBag.Comercios = _comercioRepository.GetAllComercios();
                return View();
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Error",
                    "Error al cargar formulario de usuario",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar el formulario";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult Create(Usuario usuario)
        {
            try
            {
                if (usuario.IdComercio <= 0)
                {
                    ModelState.AddModelError("IdComercio", "Seleccione un comercio válido");
                }

                var usuarioBuscado = _usuarioBusiness.GetUsuarioByIdentificacion(usuario.Identificacion);

                if (usuarioBuscado != null)
                {
                    TempData["ErrorRegistro"] = "Ya existe un usuario con esa identificación";

                    _bitacoraBusiness.RegistrarEvento(
                        "Usuarios",
                        "Error",
                        "Error al registrar usuario: identificación duplicada",
                        null,
                        usuario,
                        "Usuario duplicado"
                    );

                    ViewBag.Comercios = _comercioRepository.GetAllComercios();
                    return View(usuario);
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Comercios = _comercioRepository.GetAllComercios();
                    return View(usuario);
                }

                usuario.Estado = true;
                usuario.FechaDeRegistro = DateTime.Now;

                _usuarioBusiness.AddUsuario(usuario);

                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Registrar",
                    "Se registró un nuevo usuario en el sistema",
                    usuario,
                    null
                );

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Error",
                    "Error inesperado al registrar usuario",
                    null,
                    usuario,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Ocurrió un error al registrar el usuario";

                ViewBag.Comercios = _comercioRepository.GetAllComercios();
                return View(usuario);
            }
        }

        public IActionResult Details(int id)
        {
            try
            {
                var usuario = _usuarioBusiness.GetUsuario(id);

                if (usuario == null)
                    return NotFound();

                return View(usuario);
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Error",
                    "Error al cargar detalles de usuario",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar los detalles del usuario";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Edit(int id)
        {
            try
            {
                var usuario = _usuarioBusiness.GetUsuario(id);

                if (usuario == null)
                    return NotFound();

                ViewBag.Comercios = _comercioRepository.GetAllComercios();
                return View(usuario);
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Error",
                    "Error al cargar usuario para editar",
                    null,
                    null,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al cargar el usuario";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult Edit(Usuario usuario)
        {
            try
            {
                if (usuario.IdComercio <= 0)
                {
                    ModelState.AddModelError("IdComercio", "Seleccione un comercio válido");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Comercios = _comercioRepository.GetAllComercios();
                    return View(usuario);
                }

                var antes = _usuarioBusiness.GetUsuario(usuario.IdUsuario);

                var antesClonado = JsonSerializer.Deserialize<Usuario>(
                    JsonSerializer.Serialize(antes)
                );

                usuario.FechaDeModificacion = DateTime.Now;

                _usuarioBusiness.UpdateUsuario(usuario);

                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Editar",
                    "Se modificaron los datos de un usuario",
                    antesClonado,
                    usuario
                );

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _bitacoraBusiness.RegistrarEvento(
                    "Usuarios",
                    "Error",
                    "Error inesperado al editar usuario",
                    null,
                    usuario,
                    ex.StackTrace ?? ""
                );

                TempData["ErrorSistema"] = "Error al editar el usuario";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}