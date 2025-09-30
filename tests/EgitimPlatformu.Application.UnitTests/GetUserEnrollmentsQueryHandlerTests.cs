using AutoMapper;
using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Application.Mappings;
using EgitimPlatformu.Application.Features.Enrollments.Queries.GetUserEnrollments;
using EgitimPlatformu.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;

namespace EgitimPlatformu.Application.UnitTests
{
    public class GetUserEnrollmentsQueryHandlerTests
    {
        private readonly Mock<IEnrollmentRepository> _mockEnrollmentRepo;
        private readonly IMapper _mapper;

        public GetUserEnrollmentsQueryHandlerTests()
        {
            _mockEnrollmentRepo = new Mock<IEnrollmentRepository>();
            var mappingConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CourseProfile>();
                cfg.AddProfile<EnrollmentProfile>();
            });
            _mapper = mappingConfig.CreateMapper();
        }

        [Fact]
        public async Task Handle_WhenUserHasEnrollments_ShouldReturnListOfEnrollmentDtos()
        {
            //Arrange
            var userId = Guid.NewGuid();
            var query = new GetUserEnrollmentsQuery { UserId = userId };

            var enrollmentsFromRepo = new List<Enrollment>
            {
                new Enrollment { Id = Guid.NewGuid(), UserId = userId, Course = new Course { Title = "Kurs1" } },
                new Enrollment { Id = Guid.NewGuid(), UserId = userId, Course = new Course { Title = "Kurs2" } }
            };

            _mockEnrollmentRepo.Setup(r => r.GetUserEnrollmentAsync(userId)).ReturnsAsync(enrollmentsFromRepo);

            var handler = new GetUserEnrollmentsQueryHandler(_mockEnrollmentRepo.Object, _mapper);

            //Act
            var result = await handler.Handle(query, CancellationToken.None);

            //Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].CourseTitle.Should().Be("Kurs1"); //mapper in doğru çalıştığını kontrol ediyoruz
        }

        [Fact]
        public async Task Handle_WhenUserHasNoEnrollment_ShouldReturnEmptyList()
        {
            //Arrange
            var userId = Guid.NewGuid();
            var query = new GetUserEnrollmentsQuery { UserId = userId };

            var emptyEnrollmentsList = new List<Enrollment>();

            _mockEnrollmentRepo.Setup(r => r.GetUserEnrollmentAsync(userId)).ReturnsAsync(emptyEnrollmentsList);

            var handler = new GetUserEnrollmentsQueryHandler(_mockEnrollmentRepo.Object, _mapper);

            //Act
            var result = await handler.Handle(query, CancellationToken.None);

            //Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}