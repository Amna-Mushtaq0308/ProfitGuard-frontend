
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProfitGuard.Infrastructure.Identity;

namespace ProfitGuard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var existingUser =
                await _userManager.FindByEmailAsync(request.Email);

            if (existingUser != null)
                return BadRequest("This email is already registered.");

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                OwnerName = request.OwnerName.Trim(),
                BusinessName = request.BusinessName.Trim()
            };

            var result =
                await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return BadRequest(
                    result.Errors.Select(e => e.Description));

            return Ok(new
            {
                message = "Registration successful. You can now log in."
            });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user =
                await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return Unauthorized("Invalid email or password.");

            var result =
                await _signInManager.CheckPasswordSignInAsync(
                    user, request.Password, false);

            if (!result.Succeeded)
                return Unauthorized("Invalid email or password.");

            var key = _configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(key))
                return StatusCode(500, "JWT configuration is missing.");

            byte[] keyBytes;

            try
            {
                keyBytes = Convert.FromBase64String(key);
            }
            catch (FormatException)
            {
                return StatusCode(500, "JWT configuration is invalid.");
            }

            if (keyBytes.Length < 32)
                return StatusCode(500, "JWT signing key is too short.");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.OwnerName),
                new Claim(ClaimTypes.Email, user.Email!)
            };

            var signingKey =
                new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(
                signingKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "ProfitGuardApi",
                audience: "ProfitGuardClient",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                ownerName = user.OwnerName,
                businessName = user.BusinessName
            });
        }
    }

    public class RegisterRequest
    {
        [Required]
        [StringLength(100)]
        public string OwnerName { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string BusinessName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
