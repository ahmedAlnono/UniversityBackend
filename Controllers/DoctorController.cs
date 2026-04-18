using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Interfaces;

namespace University.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DoctorController(
        IDoctorService doctorService,
        IProgramModelService programModelService,
        ILogger<DoctorController> logger
    ) : ControllerBase
    {
        [Authorize(Roles = "Doctor")]
        [HttpGet]
        public async Task<ActionResult> GetDoctor()
        {
            try
            {
                return Ok(await doctorService.GetDoctorsAsync(GetIdRole(User)));
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to get doctore details");
                throw;
            }
        }
        [Authorize(Roles = "Doctor")]
        [HttpGet("dashboard")]
        public async Task<ActionResult> GetDoctorDashboardStatistics()
        {
            try
            {
                return Ok(await doctorService.GetDoctorDashBoardStatisticsAsync(GetIdRole(User)));
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to get docto dashboard statistics");
                throw;
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("programs")]
        public async Task<ActionResult> GetPrograms()
        {
            try
            {
                return Ok(await programModelService.GetHeadPrograms(GetIdRole(User)));
            }
            catch (System.Exception)
            {
                return BadRequest("cann't get programs");
                throw;
            }
        }


        [Authorize(Roles = "Doctor")]
        [HttpPut("update-grade")]
        public async Task<ActionResult> UpdateEnrollmentGrade([FromBody] UpdateEnrollmentGradeDto dto)
        {
            try
            {
                return Ok(await doctorService.UpdateEnrollmentGradeAsync(dto));
            }
            catch (System.Exception)
            {
                logger.LogError("Fail to update enrollment grade");
                return BadRequest("Can't update enrollment grade");
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("student-grades")]
        public async Task<ActionResult> GetStudentGrades()
        {
            try
            {
                var doctorId = GetIdRole(User);
                return Ok(await doctorService.GetStudentGradesAsync(doctorId));
            }
            catch (System.Exception)
            {
                logger.LogError("Fail to get student grades");
                return BadRequest("Can't get student grades");
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost("finish-semester")]
        public async Task<ActionResult> FinishEnrollmentsInSemester([FromBody] FinishSemester dto)
        {
            try
            {
                var doctorId = GetIdRole(User);
                return Ok(await doctorService.FinishEnrollmentsInSemester(dto, doctorId));
            }
            catch (System.Exception)
            {
                logger.LogError("Fail to finish semester enrollments");
                return BadRequest("Can't finish semester enrollments");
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