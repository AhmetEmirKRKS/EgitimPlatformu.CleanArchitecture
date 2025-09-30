using AutoMapper;
using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Features.Courses.Commands.CreateCourse;
using EgitimPlatformu.Application.Features.Courses.Commands.UpdateCourse;
using EgitimPlatformu.Domain.Entities;

namespace EgitimPlatformu.Application.Mappings
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {

            CreateMap<CreateCourseCommand, Course>();
            CreateMap<Course, CourseDetailDto>();
            CreateMap<Course, CourseDto>();
            CreateMap<UpdateCourseCommand, Course>();
        }
    }
}
