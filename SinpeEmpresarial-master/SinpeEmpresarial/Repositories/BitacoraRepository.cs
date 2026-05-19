using SinpeEmpresarial.Data;
using SinpeEmpresarial.Models;

namespace SinpeEmpresarial.Repositories
{
    public class BitacoraRepository : IBitacoraRepository
    {
        private readonly AppDbContext _context;

        public BitacoraRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<BitacoraEvento> GetAllEventos()
        {
            return _context.BitacoraEventos.ToList();
        }

        public void AddBitacora(BitacoraEvento evento)
        {
            _context.BitacoraEventos.Add(evento);
            _context.SaveChanges();
        }
    }
}