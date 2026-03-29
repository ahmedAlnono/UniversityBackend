using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Services.Interfaces;

namespace University.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CourseController(
        ICourseService courseService,
        ILogger<CourseController> logger
    ) : ControllerBase
    {
        [Authorize(Roles = "Doctor")]
        [HttpPost("course")]
        public Task<int?> AddCourse([FromBody] CreateCourseDto dto)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var id = claims.ToList()[0].Value;
                return courseService.CreateCourseAsync(dto, int.Parse(id));
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to create new course");
                throw;
            }
        }
        [Authorize(Roles = "Doctor")]
        [HttpPut("course")]
        public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseDto dto)
        {
            try
            {
                var result = await courseService.UpdateCourseAsync(dto);
                return Ok(new { Success = result });
            }
            catch (System.Exception)
            {
                return BadRequest("fail to update course");
                throw;
            }
        }


        [Authorize(Roles = "Doctor")]
        [HttpPost("course-material")]
        public async Task<IActionResult> AddCourseMaterial([FromBody] CreateCourseMaterialDto dto)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var doctorId = claims.ToList()[0].Value;
                var result = await courseService.CreateCourseMaterialAsync(dto, int.Parse(doctorId));
                return Ok(new { MaterialId = result });
            }
            catch (System.Exception)
            {
                return BadRequest("fail to create course material");
                throw;
            }
        }

        [Authorize("Student")]
        [HttpGet("student-courses/{id}")]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetAvilableCourses(int id)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var studentId = claims.ToList()[0].Value;
                return Ok(courseService.SearchAvilableCoursesAsync(int.Parse(studentId)));
            }
            catch (System.Exception)
            {
                return BadRequest("cann't get student courses");
                throw;
            }
        }
    }
}