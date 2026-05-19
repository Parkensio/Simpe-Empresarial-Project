using SinpeEmpresarial.Models;
using System.Collections.Generic;

namespace SinpeEmpresarial.Repositories
{
    public interface ICajasRepository
    {
        List<Cajas> GetAllCajas();

        List<Cajas> GetCajasByComercio(int idComercio);

        Cajas? GetCajaById(int idCaja);

        Cajas? GetCajaByTelefono(string telefono);

        Cajas? GetCajaByNombre(int idComercio, string nombre);

        void AddCaja(Cajas cajas);

        void UpdateCaja(Cajas cajas);
    }
}