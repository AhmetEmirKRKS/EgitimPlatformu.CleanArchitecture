using AutoMapper;
using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Domain.Entities;

namespace EgitimPlatformu.Application.Mappings
{
    public class EnrollmentProfile : Profile
    {
        public EnrollmentProfile()
        {
            CreateMap<Enrollment, EnrollmentDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title)); //course'daki veriyi çekip enrollment'daki coursetitle'a yolluyor

      
        }
    }
}
