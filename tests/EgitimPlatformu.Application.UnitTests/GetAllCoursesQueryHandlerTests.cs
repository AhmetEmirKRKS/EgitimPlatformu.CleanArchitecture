using AutoMapper;
using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Features.Courses.Queries.GetAllCourses;
using EgitimPlatformu.Application.Interfaces;
using EgitimPlatformu.Application.Mappings;
using EgitimPlatformu.Domain.Entities;
using FluentAssertions;
using Moq;
using System;
using Xunit;


namespace EgitimPlatformu.Application.UnitTests
{
    public class GetAllCoursesQueryHandlerTests
    {
        private readonly Mock<ICourseRepository> _mockRepo;
        private readonly IMapper _mapper;

        public GetAllCoursesQueryHandlerTests()
        {
            //Baðýmlýlýklarýn mock ve gerçeklerini hazýrlýyoruz
            _mockRepo = new Mock<ICourseRepository>();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<CourseProfile>();
            });
            _mapper = mapperConfig.CreateMapper();
        }

        [Fact]
        public async Task Handle_ShouldReturnListOfCourseDtos_WhenCoursesExist()
        {
            //Arrange (Repository'nin ne döndürmesi gerektiðini belirliyoruz)
            var courses = new List<Course>
            {
                new Course { Id = Guid.NewGuid(), Title = "C# kursu"},
                new Course { Id = Guid.NewGuid(), Title = "SQL kursu"}
            };

            //Mock repository'ye kuralý öðretiyoruz
            //Eðer GetAllAsync metodu çaðrýlýrsa, yukarýdaki 'courses' listesini döndürür
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(courses);

            //test edilcek olan handler'ý, sahte repository ve gerçek mapper ile oluþturuyoruz
            var handler = new GetAllCoursesQueryHandler(_mockRepo.Object, _mapper);

            //Act (Handler'ýn handle metodunu, boþ bir query ile çaðýrýyoruz)
            var result = await handler.Handle(new GetAllCoursesQuery(), CancellationToken.None);

            //Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<List<CourseDto>>();
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyListOfCourseDtos_WhenNoCoursesExist()
        {
            //Arrange
            var emptyCoursesList = new List<Course>(); //boþ bir kurs listesi olcak

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(emptyCoursesList);

            var handler = new GetAllCoursesQueryHandler(_mockRepo.Object, _mapper);

            //Act
            var result = await handler.Handle(new GetAllCoursesQuery(), CancellationToken.None);

            //Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}