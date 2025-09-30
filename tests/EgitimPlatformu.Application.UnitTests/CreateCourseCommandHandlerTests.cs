using AutoMapper;
using EgitimPlatformu.Application.Features.Courses.Commands.CreateCourse;
using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Application.Mappings;
using EgitimPlatformu.Domain.Entities;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EgitimPlatformu.Application.UnitTests
{
    public class CreateCourseCommandHandlerTests
    {
        private readonly Mock<ICourseRepository> _mockRepo;
        private readonly IMapper _mapper;

        public CreateCourseCommandHandlerTests()
        {
            _mockRepo = new Mock<ICourseRepository>();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CourseProfile>();
            });
            _mapper = mapperConfig.CreateMapper();
        }

        [Fact]
        public async Task Handle_WithValidCommand_ShouldCallAddAsyncOnRepositoryAndReturnNewGuid()
        {
            //Arrange
            var command = new CreateCourseCommand
            {
                Title = "Yeni test kursu",
                Description = "Bu bir test açıklamısıdır",
                Price = 150
            };

            var expectedCourseFromRepo = new Course
            {
                Id = Guid.NewGuid(),
                Title = command.Title,
                Description = command.Description,
                Price = command.Price
            };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Course>())).ReturnsAsync(expectedCourseFromRepo);

            var handler = new CreateCourseCommandHandler(_mockRepo.Object, _mapper);

            //Act
            var result = await handler.Handle(command, CancellationToken.None);

            //Assert
            result.Should().Be(expectedCourseFromRepo.Id);
            result.Should().NotBeEmpty();


            //Repository'nin AddAsnyc metodunun, herhangi bir Course nesnesiyle tam olarak 1 kez çağrıldığını doğrula
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Course>()), Times.Once);
        }
    }
}
