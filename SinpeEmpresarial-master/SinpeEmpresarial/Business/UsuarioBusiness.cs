using System.Collections.Generic;
using SinpeEmpresarial.Models;
using SinpeEmpresarial.Repositories;

namespace SinpeEmpresarial.Business
{
    public class UsuarioBusiness
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioBusiness(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public List<Usuario> GetAllUsuarios()
        {
            return _usuarioRepository.GetAllUsuarios();
        }

        public Usuario? GetUsuario(int id)
        {
            return _usuarioRepository.GetUsuario(id);
        }

        public Usuario? GetUsuarioByIdentificacion(string identificacion)
        {
            return _usuarioRepository.GetUsuarioByIdentificacion(identificacion);
        }

        public string AddUsuario(Usuario usuario)
        {
            var existe = _usuarioRepository.GetUsuarioByIdentificacion(usuario.Identificacion);
            if (existe != null)
            {
                return "Ya existe un usuario con esa identificación";
            }

            usuario.FechaDeRegistro = DateTime.Now;
            usuario.Estado = true;

            _usuarioRepository.AddUsuario(usuario);

            return "OK";
        }

        public string UpdateUsuario(Usuario usuario)
        {
            var usuarioExistente = _usuarioRepository.GetUsuario(usuario.IdUsuario);

            if (usuarioExistente == null)
            {
                return "Usuario no encontrado";
            }

            if (usuario.Identificacion != usuarioExistente.Identificacion)
            {
                var existe = _usuarioRepository.GetUsuarioByIdentificacion(usuario.Identificacion);
                if (existe != null)
                {
                    return "Ya existe otro usuario con esa identificación";
                }
            }

            usuarioExistente.Nombres = usuario.Nombres;
            usuarioExistente.PrimerApellido = usuario.PrimerApellido;
            usuarioExistente.SegundoApellido = usuario.SegundoApellido;
            usuarioExistente.Identificacion = usuario.Identificacion;
            usuarioExistente.CorreoElectronico = usuario.CorreoElectronico;
            usuarioExistente.Estado = usuario.Estado;

            usuarioExistente.FechaDeModificacion = DateTime.Now;

            _usuarioRepository.UpdateUsuario(usuarioExistente);

            return "OK";
        }

        public void DeleteUsuario(int id)
        {
            _usuarioRepository.DeleteUsuario(id);
        }
    }
}