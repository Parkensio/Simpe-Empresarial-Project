using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SinpeEmpresarial.Models
{
    [Table("Sinpe")]
    public class Sinpe
    {
        [Key]
        public int IdSinpe { get; set; }

        [Required]
        public int IdCaja { get; set; }

        [ForeignKey("IdCaja")]
        [ValidateNever]
        public Cajas? Caja { get; set; }

        [Required(ErrorMessage = "Ingrese el número de teléfono de origen")]
        [RegularExpression(@"^[0-9]{8}$", ErrorMessage = "El teléfono debe contener 8 dígitos")]
        [StringLength(10)]
        public string TelefonoOrigen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el nombre del remitente")]
        [StringLength(200)]
        public string NombreOrigen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el número de teléfono destinatario")]
        [RegularExpression(@"^[0-9]{8}$", ErrorMessage = "El teléfono debe contener 8 dígitos")]
        [StringLength(10)]
        public string TelefonoDestinatario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el nombre del destinatario")]
        [StringLength(200)]
        public string NombreDestinatario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el monto")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        public DateTime FechaDeRegistro { get; set; }

        [StringLength(50)]
        public string? Descripcion { get; set; }

        public bool Estado { get; set; } = false;
    }
}