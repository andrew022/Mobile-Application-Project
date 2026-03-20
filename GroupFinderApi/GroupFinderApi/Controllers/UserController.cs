using GroupFinderApi.DTOs.Users;
using GroupFinderApi.Mappings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GroupFinderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context; // inserting databse context
        public UserController(AppDbContext context) // initialising database context
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserListDto>>> GetUsers()
        // ActionResult allows http responses
        // IEnumerble since it can be looped and doesn't lock to 1 collection type
        {
            var users = await _context.Users
                .AsNoTracking() // helps with performance for read only queries
                .Select(u => new UserListDto(u.id, u.userName))
                .ToListAsync(); // projects only user id and username to the dto
            if (users == null || users.Count == 0) return NotFound();

            return Ok(users);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
            // ActionResult allows http responses
        {
            var user = await _context.Users
                .AsNoTracking() // peformance help
                .FirstOrDefaultAsync(u => u.id == id);
            if (user == null) return NotFound();
            return Ok(user.ToDto()); // maps the user to the user dto
        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        // ActionResult allows http responses
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.id == id);
            if (user == null) return NotFound();
            var usernameExists = await _context.Users
                .AnyAsync(u => u.userName == dto.userName && u.id != id);
            if (usernameExists) return Conflict("Username already exists.");

            var emailExists = await _context.Users
                .AnyAsync(u => u.email == dto.email && u.id != id);
            if (emailExists) return Conflict("Email already exists.");

            user.userName = dto.userName;
            user.email = dto.email;
            user.updateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(user.ToDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.id == id);
            if (user == null) return NotFound();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
