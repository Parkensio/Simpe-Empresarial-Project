using SinpeEmpresarial.Models;

namespace SinpeEmpresarial.Repositories
{
    public interface IComercioRepository
    {
        List<Comercio> GetAllComercios();

        Comercio? GetComercio(int id);

        Comercio? GetComercioByIdentificacion(string identificacion);

        void AddComercio(Comercio comercio);

        void UpdateComercio(Comercio comercio);

        void DeleteComercio(int id);
    }
}