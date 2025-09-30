using MediatR;
using System;

namespace EgitimPlatformu.Application.Features.Courses.Commands.DeleteCourse
{
    public class DeleteCourseCommand : IRequest
    {
        public Guid  Id { get; set; }
    }
}
