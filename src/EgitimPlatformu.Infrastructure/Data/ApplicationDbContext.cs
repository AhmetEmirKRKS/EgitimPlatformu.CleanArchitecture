using EgitimPlatformu.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EgitimPlatformu.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Course>()
                .Property(c => c.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Enrollment>(entity =>
            {
                //bir kaydın bir kullanıcısı olur
                entity.HasOne(e => e.User)
                .WithMany() //bir kullanıcı birden çok kursa kayıt olabilir
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

                //Bir kaydın bir kursu olur
                entity.HasOne(e => e.Course)
                .WithMany() //bir kursa birden fazla öğrenci kayıt olabilir
                .HasForeignKey(e => e.CourseId) 
                .OnDelete(DeleteBehavior.Restrict); //bir kurs silinirse, kayıtları ne olmalı?(kısıtla)
            });
                
        }
    }
}
