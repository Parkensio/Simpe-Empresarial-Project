using SinpeEmpresarial.Models;
using SinpeEmpresarial.Repositories;
using System.Text.Json;

namespace SinpeEmpresarial.Business
{
    public class SinpeBusiness
    {
        private readonly ISinpeRepository _sinpeRepository;
        private readonly ICajasRepository _cajasRepository;
        private readonly IBitacoraRepository _bitacoraRepository;

        public SinpeBusiness(
            ISinpeRepository sinpeRepository,
            ICajasRepository cajasRepository,
            IBitacoraRepository bitacoraRepository)
        {
            _sinpeRepository = sinpeRepository;
            _cajasRepository = cajasRepository;
            _bitacoraRepository = bitacoraRepository;
        }

        public List<Sinpe> ObtenerSinpes()
        {
            return _sinpeRepository.GetAllSinpes();
        }

        public List<Sinpe> ObtenerSinpesPorCaja(int idCaja)
        {
            var caja = _cajasRepository.GetCajaById(idCaja);

            if (caja == null || !caja.Estado)
                return new List<Sinpe>();

            return _sinpeRepository.GetAllSinpes()
                .Where(s => s.IdCaja == idCaja)
                .ToList();
        }

        public void RegistrarSinpe(Sinpe sinpe)
        {
            try
            {
                var telefonoDestino = (sinpe.TelefonoDestinatario ?? "").Trim();
                var telefonoOrigen = (sinpe.TelefonoOrigen ?? "").Trim();

                if (string.IsNullOrWhiteSpace(telefonoDestino))
                    throw new Exception("El teléfono destinatario es obligatorio.");

                if (string.IsNullOrWhiteSpace(telefonoOrigen))
                    throw new Exception("El teléfono origen es obligatorio.");

                if (string.IsNullOrWhiteSpace(sinpe.NombreOrigen))
                    throw new Exception("El nombre origen es obligatorio.");

                if (string.IsNullOrWhiteSpace(sinpe.NombreDestinatario))
                    throw new Exception("El nombre destinatario es obligatorio.");

                if (sinpe.Monto <= 0)
                    throw new Exception("El monto debe ser mayor a ₡0.");

                var caja = _cajasRepository.GetCajaByTelefono(telefonoDestino);

                if (caja == null)
                    throw new Exception("No existe una caja con ese número.");

                if (!caja.Estado)
                    throw new Exception("La caja está inactiva.");

                sinpe.IdCaja = caja.IdCaja;

                sinpe.FechaDeRegistro = DateTime.Now;
                sinpe.Estado = false;

                _sinpeRepository.RegistrarSinpe(sinpe);

                _bitacoraRepository.AddBitacora(new BitacoraEvento
                {
                    TablaDeEvento = "Sinpe",
                    TipoDeEvento = "Registro",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = $"SINPE ₡{sinpe.Monto} hacia {telefonoDestino}",
                    StackTrace = "",
                    DatosAnteriores = null,
                    DatosPosteriores = JsonSerializer.Serialize(new
                    {
                        sinpe.IdSinpe,
                        sinpe.TelefonoOrigen,
                        sinpe.TelefonoDestinatario,
                        sinpe.Monto,
                        sinpe.FechaDeRegistro
                    })
                });
            }
            catch (Exception ex)
            {
                _bitacoraRepository.AddBitacora(new BitacoraEvento
                {
                    TablaDeEvento = "Sinpe",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = "Error al registrar SINPE",
                    StackTrace = ex.ToString(),
                    DatosAnteriores = null,
                    DatosPosteriores = JsonSerializer.Serialize(new
                    {
                        sinpe.TelefonoOrigen,
                        sinpe.TelefonoDestinatario,
                        sinpe.Monto
                    })
                });

                throw;
            }
        }
    }
}