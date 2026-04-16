using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Interfaces;

namespace University.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ScheduleController(
        IScheduleService scheduleService
        )
    : ControllerBase
    {

        [Authorize(Roles ="Student")]
        [HttpGet("student")]
        public async Task<ActionResult> GetStudentSchedules()
        {
            try
            {
                return Ok(await scheduleService.GetStudentSchedulesAsync(GetIdRole(User)));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Doctor")]
        [HttpPost("schedules")]
        public async Task<ActionResult> CreateScheduleAsync(CreateScheduleDto dto)
        {
            try
            {
                return Ok(await scheduleService.CreateScheduleAsync(dto, GetIdRole(User)));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("programs/{programId}/schedules")]
        public async Task<ActionResult> GetProgramSchedules(int programId)
        {
            try
            {
                return Ok(await scheduleService.GetProgramSchedulesAsync(programId, GetIdRole(User)));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost]
        public async Task<ActionResult> CreateSchedule(CreateScheduleDto dto)
        {
            try
            {
                return Ok(await scheduleService.CreateScheduleAsync(dto, GetIdRole(User)));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Doctor")]
        [HttpPut]
        public async Task<ActionResult> UpdateSchedule(UpdateScheduleDto dto)
        {
            try
            {
                return Ok(await scheduleService.UpdateScheduleAsync(dto));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSchedule(int id)
        {
            try
            {
                return Ok(await scheduleService.DeleteScheduleAsync(id, GetIdRole(User)));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        private int GetIdRole(ClaimsPrincipal User)
        {
            try
            {
                return int.Parse(User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value);
            }
            catch (System.Exception)
            {
                throw new Exception("use id not found");
            }
        }

        private string GetUserRole(ClaimsPrincipal User)
        {
            try
            {
                return User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value
                }).ToList()[4].Value;
            }
            catch (System.Exception)
            {

                throw new Exception("use role not found");
            }
        }


    }
}