using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SinpeEmpresarial.Models
{
    [Table("Usuario")]
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un comercio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un comercio válido")]
        public int IdComercio { get; set; }

        [ForeignKey("IdComercio")]
        public Comercio? Comercio { get; set; }

        public Guid? IdNetUser { get; set; }

        [Required(ErrorMessage = "Ingrese los nombres")]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el primer apellido")]
        [StringLength(100)]
        public string PrimerApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el segundo apellido")]
        [StringLength(100)]
        public string SegundoApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la identificación")]
        [StringLength(10, ErrorMessage = "Máximo 10 caracteres")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Solo se permiten números")]
        public string Identificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el correo electrónico")]
        [EmailAddress(ErrorMessage = "Correo inválido")]
        [StringLength(200)]
        public string CorreoElectronico { get; set; } = string.Empty;

        public DateTime FechaDeRegistro { get; set; } = DateTime.Now;

        public DateTime? FechaDeModificacion { get; set; }

        public bool Estado { get; set; } = true;
    }
}