using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SinpeEmpresarial.API.Models
{
    [Table("ConfiguracionComercio")]
    public class ConfiguracionComercio
    {
        [Key]
        public int IdConfiguracion { get; set; }
        public int IdComercio { get; set; }
        public string TipoConexion { get; set; }
        public int Estado { get; set; }
    }
}