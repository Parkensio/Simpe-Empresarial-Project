using SinpeEmpresarial.Models;
using SinpeEmpresarial.Repositories;

namespace SinpeEmpresarial.Business
{
    public class ReporteBusiness
    {
        private readonly IReporteRepository _reporteRepository;
        private readonly IComercioRepository _comercioRepository;
        private readonly ICajasRepository _cajasRepository;
        private readonly ISinpeRepository _sinpeRepository;

        public ReporteBusiness(
            IReporteRepository reporteRepository,
            IComercioRepository comercioRepository,
            ICajasRepository cajasRepository,
            ISinpeRepository sinpeRepository)
        {
            _reporteRepository = reporteRepository;
            _comercioRepository = comercioRepository;
            _cajasRepository = cajasRepository;
            _sinpeRepository = sinpeRepository;
        }

        public List<ReporteMensual> ObtenerReportes()
        {
            return _reporteRepository.GetReportes();
        }

        public void GenerarReportes()
        {
            var comercios = _comercioRepository
                .GetAllComercios()
                .Where(c => c.Estado)
                .ToList();

            var sinpes = _sinpeRepository.GetAllSinpes();

            int mesActual = DateTime.Now.Month;
            int anioActual = DateTime.Now.Year;

            foreach (var comercio in comercios)
            {
                var cajas = _cajasRepository
                    .GetCajasByComercio(comercio.IdComercio)
                    .Where(c => c.Estado)
                    .ToList();

                var idsCajas = cajas.Select(c => c.IdCaja).ToList();

                var sinpesComercio = sinpes
                    .Where(s =>
                        idsCajas.Contains(s.IdCaja) &&
                        s.FechaDeRegistro.Month == mesActual &&
                        s.FechaDeRegistro.Year == anioActual
                    )
                    .ToList();

                int cantidadCajas = cajas.Count;
                int cantidadSinpes = sinpesComercio.Count;

                decimal montoTotal = sinpesComercio.Sum(s => s.Monto);

                decimal porcentaje = comercio.PorcentajeComision / 100m;
                decimal comision = montoTotal * porcentaje;

                var reporteExistente = _reporteRepository
                    .GetReportePorComercioYPeriodo(comercio.IdComercio, mesActual, anioActual);

                if (reporteExistente != null)
                {
                    reporteExistente.CantidadDeCajas = cantidadCajas;
                    reporteExistente.CantidadDeSINPES = cantidadSinpes;
                    reporteExistente.MontoTotalRecaudado = montoTotal;
                    reporteExistente.MontoTotalComision = comision;
                    reporteExistente.FechaDelReporte = DateTime.Now;

                    _reporteRepository.UpdateReporte(reporteExistente);
                }
                else
                {
                    var nuevoReporte = new ReporteMensual
                    {
                        IdComercio = comercio.IdComercio,
                        CantidadDeCajas = cantidadCajas,
                        CantidadDeSINPES = cantidadSinpes,
                        MontoTotalRecaudado = montoTotal,
                        MontoTotalComision = comision,
                        FechaDelReporte = DateTime.Now
                    };

                    _reporteRepository.AddReporte(nuevoReporte);
                }
            }
        }
    }
}