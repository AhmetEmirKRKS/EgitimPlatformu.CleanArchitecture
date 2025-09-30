using EgitimPlatformu.Application.DTOs;
using MediatR;

namespace EgitimPlatformu.Application.Features.Courses.Queries.GetCourseById
{
    public class GetCourseByIdQuery : IRequest<CourseDetailDto>
    {
        public Guid Id { get; set; }
    }
}
