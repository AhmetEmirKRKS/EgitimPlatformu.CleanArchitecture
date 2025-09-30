using AutoMapper;
using EgitimPlatformu.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.Features.Courses.Commands.UpdateCourse
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public UpdateCourseCommandHandler(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var courseToUpdate = await _courseRepository.GetByIdAsync(request.Id);

            if (courseToUpdate == null)
            {
                throw new Exception($"Id'si {request.Id} olan kurs bulunamadı");
            }

            _mapper.Map(request, courseToUpdate);

            await _courseRepository.UpdateAsync(courseToUpdate);
        }
    }
}
