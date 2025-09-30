using AutoMapper;
using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.Features.Enrollments.Queries.GetUserEnrollments
{
    public class GetUserEnrollmentsQueryHandler : IRequestHandler<GetUserEnrollmentsQuery, List<EnrollmentDto>>
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IMapper _mapper;
        
        public GetUserEnrollmentsQueryHandler(IEnrollmentRepository enrollmentRepository, IMapper mapper)
        {
            _enrollmentRepository = enrollmentRepository;
            _mapper = mapper;
        }

        public async Task<List<EnrollmentDto>> Handle(GetUserEnrollmentsQuery request, CancellationToken cancellationToken)
        {
            var enrollments = await _enrollmentRepository.GetUserEnrollmentAsync(request.UserId);

            var enrollmentDtos = _mapper.Map<List<EnrollmentDto>>(enrollments);

            return enrollmentDtos;
        }
    }
}
