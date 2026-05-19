using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SinpeEmpresarial.Models
{
    [Table("ReportesMensuales")]
    public class ReporteMensual
    {
        [Key]
        public int IdReporte { get; set; }

        [Required]
        public int IdComercio { get; set; }

        [Required]
        public int CantidadDeCajas { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotalRecaudado { get; set; }

        [Required]
        public int CantidadDeSINPES { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotalComision { get; set; }

        [Required]
        public DateTime FechaDelReporte { get; set; }

        [ForeignKey("IdComercio")]
        public Comercio Comercio { get; set; } = null!;
    }
}