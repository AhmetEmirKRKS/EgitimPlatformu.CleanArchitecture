using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Domain.Entities;
using EgitimPlatformu.Application.Features.Courses.Commands.DeleteCourse;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.UnitTests
{
    public class DeleteCourseCommandHandlerTests
    {
        private readonly Mock<ICourseRepository> _mockRepo;

        public DeleteCourseCommandHandlerTests()
        {
            _mockRepo = new Mock<ICourseRepository>();
        }

        [Fact]
        public async Task Handle_WithExistingCourse_ShouldCallDeleteAsyncOnRepository()
        {
            //Arrange
            var courseId = Guid.NewGuid();
            var existingCourse = new Course { Id = courseId, Title = "Silinecek Kurs" };

            var command = new DeleteCourseCommand { Id = courseId };

            _mockRepo.Setup(r => r.GetByIdAsync(courseId)).ReturnsAsync(existingCourse);

            var handler = new DeleteCourseCommandHandler(_mockRepo.Object);

            //Act
            await handler.Handle(command, CancellationToken.None);

            //Assert
            _mockRepo.Verify(r => r.DeleteAsync(existingCourse), Times.Once);

        }

        [Fact]
        public async Task Handle_WithNonExistentCourse_ShouldThrowException()
        {
            //Arrange
            var command = new DeleteCourseCommand { Id = Guid.NewGuid() };

            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Course?)null);

            var handler = new DeleteCourseCommandHandler(_mockRepo.Object);

            //Act
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            //Assert
            await act.Should().ThrowAsync<Exception>(); //bu eylem, beklediğimiz exception hatasını fırlattığını doğruluyoruz.
        }
    }
}
