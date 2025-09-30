using EgitimPlatformu.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.Interfaces
{
    public interface  IEnrollmentRepository
    {
        Task<Enrollment> AddAsync(Enrollment enrollment);
        Task<bool> IsUserEnrolledAsync(Guid courseId, Guid userId);
        Task<List<Enrollment>> GetUserEnrollmentAsync(Guid userId); 
    }
}
