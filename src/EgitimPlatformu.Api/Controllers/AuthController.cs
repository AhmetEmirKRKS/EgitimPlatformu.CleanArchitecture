using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Features.Users.Commands.LoginUser;
using EgitimPlatformu.Application.Features.Users.Commands.RegisterUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EgitimPlatformu.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var command = new RegisterUserCommand
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                Password = registerDto.Password
            };

            var result = await _mediator.Send(command);

            if (result.Succeeded)
            {
                return Ok(new { Message = "Kullanıcı başarıyla oluşturuldu" });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return BadRequest(ModelState);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var command = new LoginUserCommand
            {
                UserName = loginDto.UserName,
                Password = loginDto.Password
            };

            var token = await _mediator.Send(command);

            if (token == null)
            {
                return Unauthorized(new { Message = "Kullanıcı adı veya şifre yanlış" });
            }

            return Ok(new { Token = token });
        }
    }
}
