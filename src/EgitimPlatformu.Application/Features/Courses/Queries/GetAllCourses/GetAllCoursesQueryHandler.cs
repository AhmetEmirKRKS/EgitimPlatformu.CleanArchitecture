using AutoMapper;
using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Interfaces;
using MediatR;

namespace EgitimPlatformu.Application.Features.Courses.Queries.GetAllCourses
{
    public class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, List<CourseDto>>
    {
        private readonly IMapper _mapper;
        private readonly ICourseRepository _courseRepository;

        public GetAllCoursesQueryHandler(ICourseRepository courseRepository, IMapper mapper)
        {
            _mapper = mapper;
            _courseRepository = courseRepository;
        }

        public async Task<List<CourseDto>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
        {
            var courses = await _courseRepository.GetAllAsync(); //entitiyleri repository aracılığıyla çek

            var courseDtos = _mapper.Map<List<CourseDto>>(courses);

            return courseDtos;
        }
    }
}
