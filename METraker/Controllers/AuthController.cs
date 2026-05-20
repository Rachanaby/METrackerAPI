using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using METraker.Data;
using METraker.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace METraker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // REGISTER API
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            user.CreatedDate = DateTime.Now;

            _context.Users.Add(user);

            _context.SaveChanges();

            return Ok(new { message = "User Registered Successfully" });
        }

        // LOGIN API
        [HttpPost("login")]
        public IActionResult Login(LoginModel login)
        {
            var user = _context.Users.FirstOrDefault(x =>
                x.Email == login.Email &&
                x.Password == login.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid Email or Password" });
            }

            // Generate JWT Token
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}


