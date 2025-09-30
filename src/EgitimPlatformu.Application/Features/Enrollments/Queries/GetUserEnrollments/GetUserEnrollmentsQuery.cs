using EgitimPlatformu.Application.DTOs;
using MediatR;

namespace EgitimPlatformu.Application.Features.Enrollments.Queries.GetUserEnrollments
{
    public class GetUserEnrollmentsQuery : IRequest<List<EnrollmentDto>>
    {
        public Guid UserId { get; set; }
    }
}
