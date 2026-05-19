using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SinpeEmpresarial.API.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace SinpeEmpresarial.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApiDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApiDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("token")]
        public async Task<IActionResult> GetToken([FromBody] TokenRequestModel request)
        {
            // Buscar el comercio
            var comercio = await _context.Comercios
                .FirstOrDefaultAsync(c => c.IdComercio == request.IdComercio);

            if (comercio == null)
                return Unauthorized(new { mensaje = "Comercio no encontrado." });

            // Buscar la configuración del comercio
            var config = await _context.ConfiguracionComercio
                .FirstOrDefaultAsync(c => c.IdComercio == request.IdComercio
                                       && (c.TipoConexion == "Externa" || c.TipoConexion == "Ambas"));

            if (config == null)
                return Unauthorized(new { mensaje = "El comercio no tiene acceso al API." });

            // Generar el JWT
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiration = DateTime.UtcNow.AddMinutes(
                double.Parse(_configuration["Jwt:ExpirationMinutes"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: expiration,
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiracion = expiration
            });
        }
    }

    public class TokenRequestModel
    {
        public int IdComercio { get; set; }
    }
}