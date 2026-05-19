using SinpeEmpresarial.Models;

namespace SinpeEmpresarial.Repositories
{
    public interface ISinpeRepository
    {
        void RegistrarSinpe(Sinpe sinpe);

        List<Sinpe> GetAllSinpes();

        List<Sinpe> GetSinpesByComercio(int idComercio);
    }
}