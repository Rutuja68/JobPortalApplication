using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web.Http;
using BCrypt.Net;
using JobPortalAPI.Models;
using Microsoft.IdentityModel.Tokens;
using JobPortalAPI.Data;
using System.Web.Http.Cors;

namespace JobPortalAPI.Controllers
{
    [RoutePrefix("api/auth")]
    [EnableCors(origins: "http://localhost:4200", headers: "*", methods: "*")]
    public class AuthController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

        // ⭐ Same key in Web.config AppSettings["JwtSecretKey"]
        private const string SecretKey = "JobPortalSecretKey@2024_AtLeast32Chars!";

        // ────────────────────────────────────────────────────
        // POST api/auth/register
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("~/api/auth/register")]
        [AllowAnonymous]
        public IHttpActionResult Register([FromBody] RegisterDto dto)
        {
            try
            {
                if (dto == null
                    || string.IsNullOrWhiteSpace(dto.Email)
                    || string.IsNullOrWhiteSpace(dto.Password))
                    return BadRequest("Email and Password are required.");

                // Check duplicate email
                bool exists = _context.Users.Any(u => u.Email == dto.Email);
                if (exists)
                    return BadRequest("This email is already registered.");

                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Phone = dto.Phone,
                    Role = "User",     // ✅ Always force "User" — never from body
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                return Ok(new { message = "Registration successful! Please login." });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // POST api/auth/login
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("login")]
        [AllowAnonymous]
        public IHttpActionResult Login([FromBody] LoginDto dto)
        {
            try
            {
                if (dto == null
                    || string.IsNullOrWhiteSpace(dto.Email)
                    || string.IsNullOrWhiteSpace(dto.Password))
                    return BadRequest("Email and Password are required.");

                var user = _context.Users
                    .FirstOrDefault(u => u.Email == dto.Email && u.IsActive);

                // ✅ Never reveal which part is wrong (security)
                if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                    return Unauthorized();

                string token = GenerateJwtToken(user);

                return Ok(new
                {
                    token = token,
                    userId = user.UserId,
                    name = user.Name,
                    email = user.Email,
                    role = user.Role
                    // ✅ Password hash is NEVER returned
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // PRIVATE: Generate JWT Token
        // ────────────────────────────────────────────────────
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email,          user.Email),
                new Claim(ClaimTypes.Name,           user.Name),
                new Claim(ClaimTypes.Role,           user.Role.ToString())
                
            };

            var token = new JwtSecurityToken(
                issuer: "JobPortalAPI",
                audience: "JobPortalClient",
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    // ── DTOs (put in separate DTOs folder if preferred) ──────
    public class RegisterDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}