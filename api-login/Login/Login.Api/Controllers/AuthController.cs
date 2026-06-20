using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Login.Api.Data;

namespace Login.Api.Controllers
{
    public class LoginRequest
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.NombreUsuario == request.NombreUsuario &&
                    u.Contrasena == request.Contrasena);

            if (usuario == null)
                return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });

            if (!usuario.Estado)
                return Unauthorized(new { mensaje = "Usuario inactivo" });

            return Ok(new
            {
                nombreUsuario = usuario.NombreUsuario,
                nombre = usuario.Nombre,
                apellido = usuario.Apellido
            });
        }

        // GET: api/auth/validar/jperez
        [HttpGet("validar/{nombreUsuario}")]
        public async Task<IActionResult> ValidarSesion(string nombreUsuario)
        {
            var existe = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == nombreUsuario && u.Estado);

            if (!existe)
                return Unauthorized(new { valido = false });

            return Ok(new { valido = true });
        }
    }
}