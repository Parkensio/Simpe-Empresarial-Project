using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SinpeEmpresarial.Models
{
    [Table("Comercio")]
    public class Comercio
    {
        [Key]
        public int IdComercio { get; set; }

        public string Identificacion { get; set; } = string.Empty;

        public int TipoDeIdentificacion { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int TipoDeComercio { get; set; }

        public string Telefono { get; set; } = string.Empty;

        public string CorreoElectronico { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;

        public DateTime FechaDeRegistro { get; set; }

        public DateTime? FechaDeModificacion { get; set; }

        public bool Estado { get; set; }

        public decimal PorcentajeComision { get; set; }

        public List<Cajas> Cajas { get; set; } = new List<Cajas>();

        public List<ReporteMensual> Reportes { get; set; } = new List<ReporteMensual>();
    }
}