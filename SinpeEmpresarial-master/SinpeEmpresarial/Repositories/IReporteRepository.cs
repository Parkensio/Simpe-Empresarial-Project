using SinpeEmpresarial.Models;

namespace SinpeEmpresarial.Repositories
{
    public interface IReporteRepository
    {
        List<ReporteMensual> GetReportes();

        ReporteMensual? GetReportePorComercioYPeriodo(int idComercio, int mes, int anio);

        void AddReporte(ReporteMensual reporte);

        void UpdateReporte(ReporteMensual reporte);
    }
}