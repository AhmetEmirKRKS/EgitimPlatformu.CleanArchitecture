using AutoMapper;
using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Application.Mappings;
using EgitimPlatformu.Application.Features.Enrollments.Commands.EnrollToCourse;
using EgitimPlatformu.Domain.Entities;
using EgitimPlatformu.Application.DTOs;
using Moq;
using Xunit;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.UnitTests
{
    public class EnrollToCourseCommandHandlerTests
    {

        private readonly Mock<IEnrollmentRepository> _mockEnrollmentRepo;
        private readonly Mock<ICourseRepository> _mockCourseRepo;
        private readonly IMapper _mapper;

        public EnrollToCourseCommandHandlerTests()
        {
            _mockCourseRepo = new Mock<ICourseRepository>();
            _mockEnrollmentRepo = new Mock<IEnrollmentRepository>();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CourseProfile>();
                cfg.AddProfile<EnrollmentProfile>();
            });
            _mapper = mapperConfig.CreateMapper();
        }

        [Fact]
        public async Task Handle_WithValidData_ShouldCreateEnrollmentAndReturnDto()
        {
            //Arrange
            var courseId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var command = new EnrollToCourseCommand { CourseId = courseId, UserId = userId };

            var courseToEnroll = new Course { Id = courseId, Title = "Test Kursu" };
            var createdEnrollment = new Enrollment { Id = Guid.NewGuid(), CourseId = courseId, UserId = userId, Course = courseToEnroll};

            _mockCourseRepo.Setup(r => r.GetByIdAsync(courseId)).ReturnsAsync(courseToEnroll);

            _mockEnrollmentRepo.Setup(r => r.IsUserEnrolledAsync(courseId, userId)).ReturnsAsync(false);

            _mockEnrollmentRepo.Setup(r => r.AddAsync(It.IsAny<Enrollment>())).ReturnsAsync(createdEnrollment);

            var handler = new EnrollToCourseCommandHandler(_mockEnrollmentRepo.Object, _mockCourseRepo.Object, _mapper);

            //Act
            var result = await handler.Handle(command, CancellationToken.None);

            //Assert
            result.Should().NotBeNull();
            result.CourseId.Should().Be(courseId);
            result.CourseTitle.Should().Be("Test Kursu");

            _mockEnrollmentRepo.Verify(r => r.AddAsync(It.IsAny<Enrollment>()), Times.Once);
            
        }

        [Fact]
        public async Task Handle_WhenUserIsAlreadyEnrolled_ShouldReturnNull()
        {
            //Arrange
            var courseId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var command = new EnrollToCourseCommand { CourseId = courseId, UserId = userId };

            var courseToEnroll = new Course { Id = courseId, Title = "Test Kursu" };

            _mockCourseRepo.Setup(r => r.GetByIdAsync(courseId)).ReturnsAsync(courseToEnroll);

            _mockEnrollmentRepo.Setup(r => r.IsUserEnrolledAsync(courseId, userId)).ReturnsAsync(true);

            var handler = new EnrollToCourseCommandHandler(_mockEnrollmentRepo.Object, _mockCourseRepo.Object, _mapper);

            //Act
            var result = await handler.Handle(command, CancellationToken.None);

            //Assert
            result.Should().BeNull();

            _mockEnrollmentRepo.Verify(r => r.AddAsync(It.IsAny<Enrollment>()), Times.Never);
        }

        [Fact]
        public async Task Handle_WhenCourseDoesNotExist_ShouldReturnNull()
        {
            //Arrange
            var nonExistentCourseId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var command = new EnrollToCourseCommand { CourseId = nonExistentCourseId, UserId = userId };

            _mockCourseRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Course?)null);

            var handler = new EnrollToCourseCommandHandler(_mockEnrollmentRepo.Object, _mockCourseRepo.Object, _mapper);

            //Act
            var result = await handler.Handle(command, CancellationToken.None);

            //Assert
            result.Should().BeNull();

            _mockEnrollmentRepo.Verify(r => r.AddAsync(It.IsAny<Enrollment>()), Times.Never);
        }

    }
}
