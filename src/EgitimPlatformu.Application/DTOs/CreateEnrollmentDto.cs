using System.ComponentModel.DataAnnotations;

namespace EgitimPlatformu.Application.DTOs
{
    public class CreateEnrollmentDto
    {
        [Required]
        public Guid CourseId { get; set; }
    }
}
