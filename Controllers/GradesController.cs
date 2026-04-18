using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Interfaces;

namespace University.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GradeController(
        IGradeService gradeService,
        ILogger<GradeController> logger
    ) : ControllerBase
    {

        private int GetCurrentUserId(ClaimsPrincipal User)
        {
            var id = User.Claims.FirstOrDefault()?.Value;
            return int.Parse(id ?? "0");
        }

        [Authorize(Roles = "Student")]
        [HttpGet("my-grades")]
        public async Task<ActionResult<StudentGradesResponseDto>> GetMyGrades([FromQuery] int? semester = null)
        {
            try
            {
                var studentId = GetCurrentUserId(User);
                var result = await gradeService.GetStudentGradesAsync(studentId, semester);
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fail to get student grades");
                return BadRequest("Can't get student grades");
            }
        }

        [Authorize(Roles = "Student")]
        [HttpGet("my-grades/semesters")]
        public async Task<ActionResult<List<int>>> GetAvailableSemesters()
        {
            try
            {
                var studentId = GetCurrentUserId(User);
                var result = await gradeService.GetAvailableSemestersAsync(studentId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fail to get available semesters");
                return BadRequest("Can't get semesters");
            }
        }

        [Authorize(Roles = "Student")]
        [HttpGet("my-grades/statistics")]
        public async Task<ActionResult<SemesterStatisticsDto>> GetMyStatistics([FromQuery] int? semester = null)
        {
            try
            {
                var studentId = GetCurrentUserId(User);
                var result = await gradeService.GetStudentStatisticsAsync(studentId, semester);
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fail to get student statistics");
                return BadRequest("Can't get statistics");
            }
        }

        [Authorize(Roles = "Doctor,Admin")]
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<StudentGradesResponseDto>> GetStudentGrades(int studentId, [FromQuery] int? semester = null)
        {
            try
            {
                var result = await gradeService.GetStudentGradesAsync(studentId, semester);
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fail to get student grades for student {StudentId}", studentId);
                return BadRequest("Can't get student grades");
            }
        }
    }
}