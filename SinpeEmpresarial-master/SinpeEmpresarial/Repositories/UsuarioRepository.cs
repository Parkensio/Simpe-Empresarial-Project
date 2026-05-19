using SinpeEmpresarial.Data;
using SinpeEmpresarial.Models;

namespace SinpeEmpresarial.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Usuario> GetAllUsuarios()
        {
            return _context.Usuarios.ToList();
        }

        public Usuario? GetUsuario(int id)
        {
            return _context.Usuarios.Find(id);
        }

        public Usuario? GetUsuarioByIdentificacion(string identificacion)
        {
            return _context.Usuarios
                .FirstOrDefault(u => u.Identificacion == identificacion);
        }

        public void AddUsuario(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        public void UpdateUsuario(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
        }

        public void DeleteUsuario(int id)
        {
            var usuario = GetUsuario(id);

            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();
            }
        }
    }
}