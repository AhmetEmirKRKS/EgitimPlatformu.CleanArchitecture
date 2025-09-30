using AutoMapper;
using EgitimPlatformu.Domain.Entities;
using EgitimPlatformu.Application.Features.Users.Commands.RegisterUser;

namespace EgitimPlatformu.Application.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterUserCommand, User>();
        }
    }
}
