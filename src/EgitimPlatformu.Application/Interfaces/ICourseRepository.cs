using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Domain.Entities;
using System;
using System.Collections;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();
        Task<Course> AddAsync(Course course);
        Task<Course?> GetByIdAsync(Guid id);
        Task UpdateAsync(Course course);
        Task DeleteAsync(Course course);

    }
}
