using Bulky.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Bulky.Utilities;

namespace Bulkyweb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new ApplicationUser
            {
                Name = model.Name,
                StreetAddress = model.StreetAddress,
                City = model.City,
                State = model.State,
                PostalCode = model.PostalCode,
                CompanyId = model.CompanyId,
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            if (!string.IsNullOrEmpty(model.Role))
            {
                if (!await _roleManager.RoleExistsAsync(model.Role))
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));

                await _userManager.AddToRoleAsync(user, model.Role);
            }

            return Ok(new { Message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model, [FromServices] IConfiguration config)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Find user
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized(new { Message = "Invalid email or password" });

            // Check password
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
                return Unauthorized(new { Message = "Invalid email or password" });

            // Get roles safely
            var roles = await _userManager.GetRolesAsync(user) ?? new List<string>();

            string token;
            try
            {
                token = JwtHelper.GenerateJwtToken(user, roles, config);
                Console.WriteLine($"Generated JWT token for user: {user.Email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating JWT: {ex}");
                return StatusCode(500, new { Message = "JWT generation failed", Error = ex.Message });
            }

            return Ok(new
            {
                Message = "Login successful",
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(Convert.ToDouble(config["Jwt:ExpireMinutes"]))
            });
        }
    }
}
