using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Authentication;
using TestAuth.Dto;
using TestAuth.Services;

namespace TestAuth.Controllers
{
    [ApiController]
    public class AuthController(AuthService authService) : ControllerBase
    {
        [HttpPost("api/login")]
        public IActionResult Login([FromBody]LoginDto dto)
        {
            try
            {
                return Ok(new
                {
                    Token = authService.Login(dto.Email, dto.Password)
                });
            }
            catch (AuthenticationException ex)
            {
                return Unauthorized();
            }
        }
    }
}
