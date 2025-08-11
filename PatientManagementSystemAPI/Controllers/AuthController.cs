using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientManagementSystemAPI.Data;
using PatientManagementSystemAPI.Models;
using PatientManagementSystemAPI.DTOs;
using System.Threading.Tasks;
using System.Linq;
using BCrypt.Net;

namespace PatientManagementSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly PatientManagementSystemDbContext _context;

        public AuthController(PatientManagementSystemDbContext context)
        {
            _context = context;
        }

        // SIGNUP
        [HttpPost("signup")]
        public async Task<ActionResult<string>> Signup([FromBody] SignupDto signupDto)
        {
            if (signupDto.Password != signupDto.ConfirmPassword)
                return BadRequest("Passwords do not match.");

            var userExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == signupDto.Email.ToLower());

            if (userExists)
                return BadRequest("User already exists.");

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(signupDto.Password);

            var user = new User
            {
                Email = signupDto.Email.ToLower(),
                PasswordHash = hashedPassword,
                Role = "Admin"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("Signup successful.");
        }


        // LOGIN
        [HttpPost("login")]
        public async Task<ActionResult<bool>> Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null || string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrWhiteSpace(loginDto.Password))
                return BadRequest("Email and Password are required.");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == loginDto.Email.ToLower());

            if (user == null)
                return Unauthorized("Invalid email or password.");

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            if (!isPasswordValid)
                return Unauthorized("Invalid email or password.");

            return Ok(true);
        }


        // DELETE USER BY EMAIL
        [HttpDelete("delete/{email}")]
        public IActionResult DeleteUser(string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return NotFound("User not found.");

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok("User deleted successfully.");
        }

        // UPDATE PASSWORD
        [HttpPut("update-password")]
        public IActionResult UpdatePassword(UpdatePasswordDto updatePasswordDto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == updatePasswordDto.Email);
            if (user == null)
                return NotFound("User not found.");

            if (updatePasswordDto.NewPassword != updatePasswordDto.ConfirmPassword)
                return BadRequest("New passwords do not match.");

            var hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(updatePasswordDto.NewPassword);
            user.PasswordHash = hashedNewPassword;

            _context.SaveChanges();

            return Ok("Password updated successfully.");
        }

        // DELETE ALL USERS 
        [HttpPost("clear-users")]
        public IActionResult ClearUsers()
        {
            var users = _context.Users.ToList();
            _context.Users.RemoveRange(users);
            _context.SaveChanges();

            return Ok("All users deleted.");
        }
    }
}
