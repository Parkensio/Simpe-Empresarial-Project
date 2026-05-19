using SinpeEmpresarial.Data;
using SinpeEmpresarial.Models;
using Microsoft.EntityFrameworkCore;

namespace SinpeEmpresarial.Repositories
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly AppDbContext _context;

        public ReporteRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<ReporteMensual> GetReportes()
        {
            return _context.ReportesMensuales
                .Include(r => r.Comercio)
                .OrderByDescending(r => r.FechaDelReporte)
                .ToList();
        }

        public ReporteMensual? GetReportePorComercioYPeriodo(int idComercio, int mes, int anio)
        {
            return _context.ReportesMensuales
                .Include(r => r.Comercio)
                .FirstOrDefault(r =>
                    r.IdComercio == idComercio &&
                    r.FechaDelReporte.Month == mes &&
                    r.FechaDelReporte.Year == anio
                );
        }

        public void AddReporte(ReporteMensual reporte)
        {
            _context.ReportesMensuales.Add(reporte);
            _context.SaveChanges();
        }

        public void UpdateReporte(ReporteMensual reporte)
        {
            _context.ReportesMensuales.Update(reporte);
            _context.SaveChanges();
        }
    }
}