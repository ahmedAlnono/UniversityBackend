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

        [Authorize(Roles ="Doctor")]
        [HttpGet("programs/{programId}/schedules")]
        public async Task<ActionResult> GetProgramSchedules(int programId)
        {
            try
            {
                return Ok(await programModelService.GetProgramSchedulesAsync(programId,GetIdRole(User)));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex);
            }
        }
        
        [Authorize(Roles ="Doctor")]
        [HttpPost("schedules")]
        public async Task<ActionResult> CreateScheduleAsync(CreateScheduleDto dto)
        {
            try
            {
                return Ok(await doctorService.CreateScheduleAsync(dto,GetIdRole(User) ));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex);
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