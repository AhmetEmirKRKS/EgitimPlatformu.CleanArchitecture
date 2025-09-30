using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Domain.Entities;
using MediatR;
using System;
using System.Threading.Tasks;
using System.Threading;
using AutoMapper;


namespace EgitimPlatformu.Application.Features.Enrollments.Commands.EnrollToCourse
{
    public class EnrollToCourseCommandHandler : IRequestHandler<EnrollToCourseCommand, EnrollmentDto?>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public EnrollToCourseCommandHandler(IEnrollmentRepository enrollmentRepository, ICourseRepository courseRepository, IMapper mapper)
        {
            _enrollmentRepository = enrollmentRepository;
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<EnrollmentDto?> Handle(EnrollToCourseCommand request, CancellationToken cancellationToken)
        {
            var courseToEnroll = await  _courseRepository.GetByIdAsync(request.CourseId);
            if (courseToEnroll == null) return null;

            var isAlreadyEnrolled = await _enrollmentRepository.IsUserEnrolledAsync(request.CourseId, request.UserId);
            if (isAlreadyEnrolled) return null;

            var newEnrollment = new Enrollment
            {
                CourseId = request.CourseId,
                UserId = request.UserId,
                CreatedDate = DateTime.UtcNow
            };

            var createEnrollment = await _enrollmentRepository.AddAsync(newEnrollment); //veritabanına eklenmesi için

            return _mapper.Map<EnrollmentDto>(createEnrollment);
        }
    }
}
