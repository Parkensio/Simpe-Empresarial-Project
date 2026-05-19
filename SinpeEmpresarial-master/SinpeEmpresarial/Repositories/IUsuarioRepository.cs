using SinpeEmpresarial.Models;
using System.Collections.Generic;

namespace SinpeEmpresarial.Repositories
{
    public interface IUsuarioRepository
    {
        List<Usuario> GetAllUsuarios();

        Usuario? GetUsuario(int id);

        Usuario? GetUsuarioByIdentificacion(string identificacion);

        void AddUsuario(Usuario usuario);

        void UpdateUsuario(Usuario usuario);

        void DeleteUsuario(int id);
    }
}