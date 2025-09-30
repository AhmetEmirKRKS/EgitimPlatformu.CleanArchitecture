using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using EgitimPlatformu.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;


namespace EgitimPlatformu.Application.Features.Users.Commands.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, IdentityResult>
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        

        public RegisterUserCommandHandler(UserManager<User> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IdentityResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var userToCreate = _mapper.Map<User>(request);

            var result = await _userManager.CreateAsync(userToCreate, request.Password);

            if(result.Succeeded)
            {
                await _userManager.AddToRoleAsync(userToCreate, "Ogrenci");
            }
            return result;
        }
    }
}
