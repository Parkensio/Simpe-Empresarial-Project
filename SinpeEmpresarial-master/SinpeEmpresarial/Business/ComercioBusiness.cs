using System.Collections.Generic;
using SinpeEmpresarial.Models;
using SinpeEmpresarial.Repositories;

namespace SinpeEmpresarial.Business
{
    public class ComercioBusiness
    {
        private readonly IComercioRepository _comercioRepository;

        public ComercioBusiness(IComercioRepository comercioRepository)
        {
            _comercioRepository = comercioRepository;
        }

        public List<Comercio> GetAllComercios()
        {
            return _comercioRepository.GetAllComercios();
        }

        public Comercio? GetComercio(int id)
        {
            return _comercioRepository.GetComercio(id);
        }

        public Comercio? GetComercioByIdentificacion(string identificacion)
        {
            return _comercioRepository.GetComercioByIdentificacion(identificacion);
        }

        public void AddComercio(Comercio comercio)
        {
            _comercioRepository.AddComercio(comercio);
        }

        public void UpdateComercio(Comercio comercio)
        {
            _comercioRepository.UpdateComercio(comercio);
        }
    }
}