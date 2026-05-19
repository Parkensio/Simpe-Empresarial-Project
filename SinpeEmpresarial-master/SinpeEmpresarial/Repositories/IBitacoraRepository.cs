using SinpeEmpresarial.Models;

namespace SinpeEmpresarial.Repositories
{
    public interface IBitacoraRepository
    {
        List<BitacoraEvento> GetAllEventos();

        void AddBitacora(BitacoraEvento evento);
    }
}