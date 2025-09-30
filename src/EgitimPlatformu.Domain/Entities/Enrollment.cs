using System;

namespace EgitimPlatformu.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        public Guid CourseId { get; set; } //fg -> hangi kursa kayıt olunduğunu belirtir
        public Guid UserId { get; set; } //fg -> hangi öğrencinin kayıt olduğunu belirtir
        public Course Course { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
