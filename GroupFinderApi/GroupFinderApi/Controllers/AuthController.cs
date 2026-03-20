using GroupFinderApi.DTOs.Auth;
using GroupFinderApi.DTOs.Users;
using GroupFinderApi.Mappings;
using GroupFinderApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GroupFinderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context; // inserting databse context
        private readonly IPasswordHasher<User> _passwordHasher; // injecting password hasher
        private readonly IConfiguration _configuration; // inject to access app settings
        public AuthController(AppDbContext context, IPasswordHasher<User> passwordHasher, IConfiguration configuration) // initialising all injections
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(UserRegisterDto dto)
        // ActionResult allows http responses
        {
            var exists = await _context.Users
                .AnyAsync(u => u.userName == dto.userName || u.email == dto.email);
            if (exists) return Conflict("Username or email already exists.");

            var user = new User // creating the new user object
            {
                userName = dto.userName,
                email = dto.email,
                createDate = DateTime.UtcNow,
                updateDate = DateTime.UtcNow
            };
            user.passwordHash = _passwordHasher.HashPassword(user, dto.password); // hashes the password
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(
                actionName: nameof(UserController.GetUser),
                controllerName: "User",
                routeValues: new { id = user.id },
                value: user.ToDto()
             );
        }
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto dto)
        // ActionResult allows http responses
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                u.userName == dto.userNameOrEmail || u.email == dto.userNameOrEmail);
            if (user == null) return Unauthorized("Invalid username/email or password.");

            var passwordCheck = _passwordHasher.VerifyHashedPassword(user, user.passwordHash, dto.password);
            if (passwordCheck == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid username/email or password.");
            }
            var token = GenerateToken(user); // generates token based on user
            return Ok(new AuthResponseDto
            {
                user = user.ToDto(),
                token = token
            });
        }
        private string GenerateToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)); // pulls key from config
            var credentials = new SigningCredentials(
                securityKey, SecurityAlgorithms.HmacSha256); // creates cred using hmac sha256
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, user.userName)
            };
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
             );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
