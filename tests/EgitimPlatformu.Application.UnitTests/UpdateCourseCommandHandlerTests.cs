using AutoMapper;
using EgitimPlatformu.Application.Features.Courses.Commands.UpdateCourse;
using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Application.Mappings;
using EgitimPlatformu.Domain.Entities;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;

namespace EgitimPlatformu.Application.UnitTests
{
    public class UpdateCourseCommandHandlerTests
    {
        private readonly Mock<ICourseRepository> _mockRepo;
        private readonly IMapper _mapper;

        public UpdateCourseCommandHandlerTests()
        {
            _mockRepo = new Mock<ICourseRepository>();
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CourseProfile>();
            });
            _mapper = mapperConfig.CreateMapper();
        }

        [Fact]
        public async Task Handle_WithExistingCourse_ShouldUpdateCourseAndCallRepository()
        {
            //Arrange
            var existingCourse = new Course { Id = Guid.NewGuid(), Title = "Eski Başlık" };

            var command = new UpdateCourseCommand
            {
                Id = existingCourse.Id,
                Title = "Yeni Başlık",
                Description = "Yeni Açıklama",
                Price = 200
            };

            _mockRepo.Setup(r => r.GetByIdAsync(existingCourse.Id)).ReturnsAsync(existingCourse);

            var handler = new UpdateCourseCommandHandler(_mockRepo.Object, _mapper);

            //Act
            await handler.Handle(command, CancellationToken.None);

            //Assert
            _mockRepo.Verify(r => r.UpdateAsync(It.Is<Course>(c => c.Title == "Yeni Başlık")), Times.Once);
        }

        [Fact]
        public async Task Handle_WithNoExistentCourse_ShouldThrowException()
        {
            //Arrange
            var command = new UpdateCourseCommand { Id = Guid.NewGuid() }; //var olmayan bir id

            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Course?)null);

            var handler = new UpdateCourseCommandHandler(_mockRepo.Object, _mapper);

            //Act
            //Handler'ı çağırma işlemini bir Func<Task> içine alıyoruz
            Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

            //Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage($"ID'si {command.Id} olan kurs bulunamadı");
        }
    }
}
