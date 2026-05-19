using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SinpeEmpresarial.API.Models
{
    [Table("Comercio")]
    public class Comercio
    {
        [Key]
        public int IdComercio { get; set; }
        public string Nombre { get; set; }
        public int Estado { get; set; }
    }
}