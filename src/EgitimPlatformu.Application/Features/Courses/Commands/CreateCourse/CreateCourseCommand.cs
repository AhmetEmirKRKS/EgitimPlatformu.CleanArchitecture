using EgitimPlatformu.Application.DTOs;
using MediatR;
using System;

namespace EgitimPlatformu.Application.Features.Courses.Commands.CreateCourse
{
    public class CreateCourseCommand : IRequest<Guid> //Guid tipinde veri döndürcez(yeni kursun id'si)
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
