using SinpeEmpresarial.Models;
using SinpeEmpresarial.Repositories;

namespace SinpeEmpresarial.Business
{
    public class CajasBusiness
    {
        private readonly ICajasRepository _cajaRepository;

        public CajasBusiness(ICajasRepository cajaRepository)
        {
            _cajaRepository = cajaRepository;
        }

        public List<Cajas> GetCajasPorComercio(int idComercio)
        {
            return _cajaRepository.GetCajasByComercio(idComercio);
        }

        public Cajas? GetCaja(int id)
        {
            return _cajaRepository.GetCajaById(id);
        }

        public Cajas? GetCajaByTelefono(string telefono)
        {
            return _cajaRepository.GetCajaByTelefono(telefono);
        }

        public Cajas? GetCajaByNombre(int idComercio, string nombre)
        {
            return _cajaRepository.GetCajaByNombre(idComercio, nombre);
        }

        public void AddCaja(Cajas caja)
        {
            caja.FechaDeRegistro = DateTime.Now;
            caja.Estado = true;

            _cajaRepository.AddCaja(caja);
        }

        public void UpdateCaja(Cajas caja)
        {
            caja.FechaDeModificacion = DateTime.Now;

            _cajaRepository.UpdateCaja(caja);
        }
    }
}