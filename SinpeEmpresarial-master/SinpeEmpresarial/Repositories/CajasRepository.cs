using SinpeEmpresarial.Data;
using SinpeEmpresarial.Models;
using System.Collections.Generic;
using System.Linq;

namespace SinpeEmpresarial.Repositories
{
    public class CajasRepository : ICajasRepository
    {
        private readonly AppDbContext _context;

        public CajasRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Cajas> GetAllCajas()
        {
            return _context.Cajas.ToList();
        }

        public List<Cajas> GetCajasByComercio(int idComercio)
        {
            return _context.Cajas
                .Where(c => c.IdComercio == idComercio)
                .ToList();
        }

        public Cajas? GetCajaById(int idCaja)
        {
            return _context.Cajas
                .FirstOrDefault(c => c.IdCaja == idCaja);
        }

        public Cajas? GetCajaByTelefono(string telefono)
        {
            var tel = telefono?.Trim();

            return _context.Cajas
                .FirstOrDefault(c =>
                    c.TelefonoSINPE != null &&
                    c.TelefonoSINPE.Trim() == tel
                );
        }

        public Cajas? GetCajaByNombre(int idComercio, string nombre)
        {
            return _context.Cajas
                .FirstOrDefault(c =>
                    c.IdComercio == idComercio &&
                    c.Nombre == nombre
                );
        }

        public void AddCaja(Cajas cajas)
        {
            _context.Cajas.Add(cajas);
            _context.SaveChanges();
        }

        public void UpdateCaja(Cajas cajas)
        {
            var cajaDB = _context.Cajas
                .FirstOrDefault(c => c.IdCaja == cajas.IdCaja);

            if (cajaDB != null)
            {
                cajaDB.Nombre = cajas.Nombre;
                cajaDB.Descripcion = cajas.Descripcion;
                cajaDB.TelefonoSINPE = cajas.TelefonoSINPE;
                cajaDB.Estado = cajas.Estado;
                cajaDB.FechaDeModificacion = cajas.FechaDeModificacion;

                _context.SaveChanges();
            }
        }
    }
}