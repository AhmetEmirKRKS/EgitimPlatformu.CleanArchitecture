using EgitimPlatformu.Application.Features.Enrollments.Commands.EnrollToCourse;
using EgitimPlatformu.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using EgitimPlatformu.Application.Features.Enrollments.Queries.GetUserEnrollments;

namespace EgitimPlatformu.Api.Controllers
{
    [Authorize] //tüm işlemler için giriş yapmak zorunludur
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnrollmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = "Ogrenci")]
        public async Task<IActionResult> EnrollToCourse([FromBody] CreateEnrollmentDto createEnrollmentDto)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //Guide çevirme işlemi
            if(!Guid.TryParse(userIdString, out Guid userId))
            {
                return Unauthorized();
            }

            var command = new EnrollToCourseCommand
            {
                CourseId = createEnrollmentDto.CourseId,
                UserId = userId
            };

            var result = await _mediator.Send(command);

            if(result == null)
            {
                return BadRequest(new { Message = "Kursa kaydolunamadı kurs mevcut olamayabilri veya zaten kayıtlı olabilirsin" });
            }

            return Ok(result);

        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            //Giriş yapmış bir kullancının kimliğini token'dan güvenli bir şekilde alıcaz
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!Guid.TryParse(userIdString, out Guid userId))
            {
                return Unauthorized();
            }

            var query = new GetUserEnrollmentsQuery { UserId = userId };

            var result = await _mediator.Send(query);

            return Ok(result);

        }

    }
}
