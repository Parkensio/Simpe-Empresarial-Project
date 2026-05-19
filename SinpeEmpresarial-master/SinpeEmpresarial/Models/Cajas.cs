using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SinpeEmpresarial.Models
{
    [Table("Cajas")]
    public class Cajas
    {
        [Key]
        public int IdCaja { get; set; }

        [Required]
        public int IdComercio { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string TelefonoSINPE { get; set; } = string.Empty;

        public DateTime FechaDeRegistro { get; set; }

        public DateTime? FechaDeModificacion { get; set; }

        public bool Estado { get; set; }

        [ForeignKey("IdComercio")]
        [ValidateNever]
        public Comercio? Comercio { get; set; }

        [ValidateNever]
        public List<Sinpe> Sinpes { get; set; } = new List<Sinpe>();
    }
}