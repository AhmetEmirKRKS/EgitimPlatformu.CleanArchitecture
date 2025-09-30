using EgitimPlatformu.Application.DTOs;
using MediatR;
using System;

namespace EgitimPlatformu.Application.Features.Enrollments.Commands.EnrollToCourse
{
    public class EnrollToCourseCommand : IRequest<EnrollmentDto?>
    {
        public Guid CourseId { get; set; }
        public Guid UserId { get; set; }
    }
}
