using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Services.Interfaces;

namespace University.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EnrollmentController(
        IEnrollmentService enrollmentService,
        ILogger<EnrollmentController> logger
    ) : ControllerBase
    {
        [Authorize(Roles = "Student")]
        [HttpPost("")]
        public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentDto dto)
        {
            try
            {
                dto.StudentId = GetIdRole(User);
                var result = await enrollmentService.CreateEnrollment(dto);
                return Ok(new { EnrollmentId = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to create new enrollment");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor,Admin")]
        [HttpPut("enrollment")]
        public async Task<IActionResult> UpdateEnrollment([FromBody] UpdateEnrollmentDto dto)
        {
            try
            {
                var result = await enrollmentService.UpdateEnrollment(dto);
                return Ok(new { Success = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to update enrollment");
                return BadRequest(new { Message = ex.Message });
            }
        }
        [Authorize(Roles = "Student")]
        [HttpGet("my-enrollments")]
        public async Task<IActionResult> GetMyEnrollments()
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
                var result = await enrollmentService.GetEnrollmentsByStudentIdAsync(int.Parse(studentId));
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get enrollments");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("course/{courseId}/enrollments")]
        public async Task<ActionResult<IEnumerable<EnrollmentDto>>> GetCourseEnrollments(int courseId)
        {
            try
            {
                var result = await enrollmentService.GetEnrollmentsByCourseIdAsync(courseId);
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get course enrollments");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Student")]
        [HttpGet("GPA")]
        public async Task<ActionResult> GetGPA()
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
                var gpa = await enrollmentService.GetStudentGPA(int.Parse(studentId));
                return Ok(gpa);
            }
            catch (System.Exception)
            {
                return BadRequest("cann't get the gpa");
                throw;
            }
        }


        [HttpDelete("{enrollmentId}")]
        [Authorize(Roles = "Student,Doctor,Admin")]
        public async Task<IActionResult> DropEnrollment(int enrollmentId)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList();
                var currentUserId = claims[0].Value;
                var currentRole = claims[4].Value;

                var result = await enrollmentService.DropEnrollment(enrollmentId, int.Parse(currentUserId), currentRole);
                return Ok(new { Success = true, Message = "Successfully dropped from course" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
        }

        // 2. Get Student GPA (Admin/Doctor view)
        [HttpGet("student/{studentId}/gpa")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> GetStudentGPA(int studentId)
        {
            try
            {
                var gpa = await enrollmentService.GetStudentGPA(studentId);
                return Ok(new { Success = true, GPA = Math.Round(gpa, 2), StudentId = studentId });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        // 3. Bulk Enroll Students
        [HttpPost("bulk")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BulkEnrollStudents([FromBody] BulkEnrollmentDto dto)
        {
            try
            {
                var result = await enrollmentService.BulkEnrollStudentsAsync(dto.CourseId, dto.StudentIds);
                return Ok(new { Success = true, Successful = result.Successful, Failed = result.Failed });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        // 4. Get Course Statistics
        [HttpGet("course/{courseId}/statistics")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> GetCourseStatistics(int courseId)
        {
            try
            {
                var stats = await enrollmentService.GetCourseStatisticsAsync(courseId);
                return Ok(new { Success = true, Statistics = stats });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        // 5. Get Single Enrollment Details
        [HttpGet("{enrollmentId}")]
        [Authorize]
        public async Task<IActionResult> GetEnrollmentDetails(int enrollmentId)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList();
                var currentUserId = claims[0].Value;
                var currentRole = claims[4].Value;

                var enrollment = await enrollmentService.GetEnrollmentDetailsAsync(enrollmentId, int.Parse(currentUserId), currentRole);
                return Ok(new { Success = true, Data = enrollment });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
        }

        // 6. Update Grade Only
        [HttpPatch("{enrollmentId}/grade")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> UpdateGrade(int enrollmentId, [FromBody] UpdateGradeDto dto)
        {
            try
            {
                var result = await enrollmentService.UpdateGradeAsync(enrollmentId, dto.Grade, dto.Feedback);
                return Ok(new { Success = true, Message = "Grade updated successfully" });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        private int GetIdRole(ClaimsPrincipal User)
        {
            var id = User.Claims.Select(c => new
            {
                Type = c.Type,
                Value = c.Value,
                ValueType = c.ValueType
            }).ToList()[0].Value;
            return int.Parse(id);
        }

    }
}