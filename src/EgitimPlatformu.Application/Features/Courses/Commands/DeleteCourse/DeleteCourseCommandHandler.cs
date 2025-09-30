using AutoMapper;
using EgitimPlatformu.Application.Interfaces;
using MediatR;

namespace EgitimPlatformu.Application.Features.Courses.Commands.DeleteCourse
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand>
    {
        private readonly ICourseRepository _courseRepository;
    
        public DeleteCourseCommandHandler(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            var courseToDelete = await _courseRepository.GetByIdAsync(request.Id);

            if(courseToDelete == null)
            {
                throw new Exception($"ID'si:{request.Id} olan kurs bulunamadı");
            }

            await _courseRepository.DeleteAsync(courseToDelete);
        }
    }

}
