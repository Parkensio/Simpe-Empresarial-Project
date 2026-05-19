using Microsoft.EntityFrameworkCore;
using SinpeEmpresarial.API.Models;

namespace SinpeEmpresarial.API.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
        {
        }

        public DbSet<Comercio> Comercios { get; set; }
        public DbSet<ConfiguracionComercio> ConfiguracionComercio { get; set; }
    }
}
