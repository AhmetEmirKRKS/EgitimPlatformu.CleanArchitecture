using EgitimPlatformu.Application.DTOs;
using MediatR;

namespace EgitimPlatformu.Application.Features.Courses.Queries.GetAllCourses
{
    public class GetAllCoursesQuery : IRequest<List<CourseDto>>
    {
        //bu sorguda herhangi bir parametreye ihtiyaç yok çünkü tüm kursları listelicez
    }
}
