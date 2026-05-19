using SinpeEmpresarial.Data;
using SinpeEmpresarial.Models;
using Microsoft.EntityFrameworkCore;

namespace SinpeEmpresarial.Repositories
{
    public class ComercioRepository : IComercioRepository
    {
        private readonly AppDbContext _context;

        public ComercioRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Comercio> GetAllComercios()
        {
            return _context.Comercios.ToList();
        }

        public Comercio? GetComercio(int id)
        {
            return _context.Comercios.Find(id);
        }

        public Comercio? GetComercioByIdentificacion(string identificacion)
        {
            return _context.Comercios
                .FirstOrDefault(c => c.Identificacion == identificacion);
        }

        public void AddComercio(Comercio comercio)
        {
            _context.Comercios.Add(comercio);
            _context.SaveChanges();
        }

        public void UpdateComercio(Comercio comercio)
        {
            var comercioDB = _context.Comercios
                .FirstOrDefault(c => c.IdComercio == comercio.IdComercio);

            if (comercioDB != null)
            {
                comercioDB.Identificacion = comercio.Identificacion;
                comercioDB.TipoDeIdentificacion = comercio.TipoDeIdentificacion;
                comercioDB.Nombre = comercio.Nombre;
                comercioDB.TipoDeComercio = comercio.TipoDeComercio;
                comercioDB.Telefono = comercio.Telefono;
                comercioDB.CorreoElectronico = comercio.CorreoElectronico;
                comercioDB.Direccion = comercio.Direccion;
                comercioDB.Estado = comercio.Estado;
                comercioDB.FechaDeModificacion = DateTime.Now;

                _context.SaveChanges();
            }
        }

        public void DeleteComercio(int id)
        {
            var comercio = _context.Comercios.Find(id);

            if (comercio != null)
            {
                _context.Comercios.Remove(comercio);
                _context.SaveChanges();
            }
        }
    }
}