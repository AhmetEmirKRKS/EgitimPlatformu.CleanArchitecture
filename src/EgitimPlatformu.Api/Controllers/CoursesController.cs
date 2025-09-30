using EgitimPlatformu.Application.DTOs;
using EgitimPlatformu.Application.Features.Courses.Commands.CreateCourse;
using EgitimPlatformu.Application.Features.Courses.Commands.UpdateCourse;
using EgitimPlatformu.Application.Features.Courses.Commands.DeleteCourse;
using EgitimPlatformu.Application.Features.Courses.Queries.GetAllCourses;
using EgitimPlatformu.Application.Features.Courses.Queries.GetCourseById;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EgitimPlatformu.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CoursesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllCoursesQuery(); //isteği query nesnesine çevirdik

            //bu query'i mediatr'ye götürüyoruz ve mediatr arka planda doğru handler'ı bulup çalıştırcak
            var result = await _mediator.Send(query);

            return Ok(result);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetCourseByIdQuery { Id = id };
            var result = await _mediator.Send(query);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Egitmen")]
        public async Task<IActionResult> Create([FromBody] CreateCourseDto createCourseDto)
        {
            var command = new CreateCourseCommand
            {
                Title = createCourseDto.Title,
                Description = createCourseDto.Description,
                Price = createCourseDto.Price
            };

            //komutları mediatr'yi aracılığyla Application katmanına gönderiyoruz
            var newCourseId = await _mediator.Send(command);

            return Ok(newCourseId);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Egitmen")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseDto updateCourseDto)
        {
            var command = new UpdateCourseCommand
            {
                Id = id, //url'den gelir
                Title = updateCourseDto.Title,
                Description = updateCourseDto.Description,
                Price = updateCourseDto.Price
            };

            await _mediator.Send(command);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Egitmen")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteCourseCommand { Id = id };
            await _mediator.Send(command);
            return NoContent();
        }

    }
}
