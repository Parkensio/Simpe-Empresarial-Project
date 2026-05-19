using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using SinpeEmpresarial.Models;
using SinpeEmpresarial.Repositories;

namespace SinpeEmpresarial.Business
{
    public class BitacoraBusiness
    {
        private readonly IBitacoraRepository _bitacoraRepository;

        public BitacoraBusiness(IBitacoraRepository bitacoraRepository)
        {
            _bitacoraRepository = bitacoraRepository;
        }

        public List<BitacoraEvento> GetAllEventos()
        {
            return _bitacoraRepository.GetAllEventos()
                .OrderByDescending(e => e.FechaDeEvento)
                .ToList();
        }

        public void RegistrarEvento(
            string tabla,
            string tipo,
            string descripcion,
            object? datosAntes = null,
            object? datosDespues = null,
            string stackTrace = ""
        )
        {
            try
            {
                var evento = new BitacoraEvento
                {
                    TablaDeEvento = tabla,
                    TipoDeEvento = tipo,
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = descripcion,
                    StackTrace = stackTrace ?? "",

                    DatosAnteriores = datosAntes != null
                        ? JsonSerializer.Serialize(datosAntes)
                        : null,

                    DatosPosteriores = datosDespues != null
                        ? JsonSerializer.Serialize(datosDespues)
                        : null
                };

                _bitacoraRepository.AddBitacora(evento);
            }
            catch (Exception ex)
            {
                var eventoError = new BitacoraEvento
                {
                    TablaDeEvento = tabla,
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace ?? "",
                    DatosAnteriores = null,
                    DatosPosteriores = null
                };

                _bitacoraRepository.AddBitacora(eventoError);
            }
        }
    }
}