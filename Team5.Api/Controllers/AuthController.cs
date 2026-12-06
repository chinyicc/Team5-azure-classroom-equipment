using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Team5.Api.DTOs;
using Team5.Api.Models;

namespace Team5.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly UserManager<ApplicationUser> userManager;

        public AuthController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        // POST api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            ApplicationUser? user = await userManager.FindByEmailAsync(dto.Email);

            // Same message for "no such email" and "wrong password", so nobody can guess which emails exist.
            if (user == null || !user.IsActive)
            {
                return Unauthorized("Invalid email or password.");
            }

            var result = await signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                return Unauthorized("Invalid email or password.");
            }

            // The login cookie is now in the response. Send back who logged in.
            return Ok(await ToUserDto(user));
        }

        // POST api/auth/logout
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return NoContent();
        }

        // GET api/auth/me : who is logged in right now
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            ApplicationUser? user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }
            return Ok(await ToUserDto(user));
        }

        private async Task<UserDto> ToUserDto(ApplicationUser user) => new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = await userManager.GetRolesAsync(user)
        };
    }
}