using System;


namespace EgitimPlatformu.Application.DTOs
{
    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedDate { get; set; }

        //ilişkili kurs bilgileri
        public Guid CourseId { get;set; }
        public string CourseTitle { get; set; } = string.Empty;
    }
}
