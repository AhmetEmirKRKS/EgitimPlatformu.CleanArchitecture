using AutoMapper;
using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Domain.Entities;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.Features.Courses.Commands.CreateCourse
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Guid>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public CreateCourseCommandHandler(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var courseEntity = _mapper.Map<Course>(request);

            var newCourse = await _courseRepository.AddAsync(courseEntity);

            return newCourse.Id; //veritabanından dönen yeni kursun Id'sini geri döndür
        }
    }
}
