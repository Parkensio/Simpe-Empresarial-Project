using SinpeEmpresarial.Data;
using SinpeEmpresarial.Models;
using Microsoft.EntityFrameworkCore;

namespace SinpeEmpresarial.Repositories
{
    public class SinpeRepository : ISinpeRepository
    {
        private readonly AppDbContext _context;

        public SinpeRepository(AppDbContext context)
        {
            _context = context;
        }

        public void RegistrarSinpe(Sinpe sinpe)
        {
            _context.Sinpes.Add(sinpe);
            _context.SaveChanges();
        }

        public List<Sinpe> GetAllSinpes()
        {
            return _context.Sinpes
                .Include(s => s.Caja)
                .AsNoTracking()
                .ToList();
        }

        public List<Sinpe> GetSinpesByComercio(int idComercio)
        {
            return _context.Sinpes
                .Include(s => s.Caja)
                .Where(s => s.Caja != null && s.Caja.IdComercio == idComercio)
                .AsNoTracking()
                .ToList();
        }
    }
}