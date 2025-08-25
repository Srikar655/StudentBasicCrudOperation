using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentProjectWithAngular.DTOS;
using StudentProjectWithAngular.Models;

namespace StudentProjectWithAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var userExists = await _userManager.FindByNameAsync(registerDto.Username);
            if (userExists != null)
                return BadRequest(new { message = "Username already exists!" });

            var user = new ApplicationUser
            {
                UserName = registerDto.Username,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                SecurityStamp = Guid.NewGuid().ToString() 
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = "User creation failed!", errors = result.Errors });
            }

            // Assign a default role
            await _userManager.AddToRoleAsync(user, "User");

            return Ok(new { message = "User created successfully!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _userManager.FindByNameAsync(loginDto.Username);

            if (user != null && await _userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                var token = _tokenService.CreateToken(user, userRoles);

                return Ok(new LoginResponseDto(token));
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }

        [HttpGet("protected-data")]
        [Authorize] 
        public IActionResult GetProtectedData()
        {
            return Ok($"Hello {User.Identity?.Name}, you are authenticated.");
        }

        [HttpGet("admin-data")]
        [Authorize(Roles = "User")] 
        public IActionResult GetAdminData()
        {
            return Ok($"Hello {User.Identity?.Name}, you are an Admin.");
        }
    }
}
