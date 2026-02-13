using GlossaryAPI.Auth;
using GlossaryAPI.Data;
using GlossaryAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GlossaryAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly GlossaryDbContext _context;
        private readonly JwtTokenService _jwt;

        public AuthController(GlossaryDbContext context, JwtTokenService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto) 
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Username and password are required." });


            var user = _context.Users
                .FirstOrDefault(u => u.Username == dto.Username && u.Password == dto.Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid username or password." });

            var token = _jwt.GenerateToken(user.Username);
            return Ok(new { token }); 
        }
    }
}
