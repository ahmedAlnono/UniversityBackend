using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Services.Interfaces;

namespace University.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentsController(IDepartmentService departmentService, ILogger<DepartmentsController> logger) : ControllerBase
    {

        [Authorize(Roles = "Admin")]
        [HttpPost("department")]
        public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentDto dto)
        {
            try
            {
                var result = await departmentService.CreateDepartmentAsync(dto);
                return Ok(new { DepartmentId = result });
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to create new department");
                throw;
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("department")]
        public async Task<IActionResult> UpdateDepartment([FromBody] UpdateDepartmentDto dto)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var headOfDepartmentId = claims.ToList()[0].Value;
                var result = await departmentService.UpdateDepartmentAsync(dto, int.Parse(headOfDepartmentId));
                return Ok(new { Success = result });
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to update department");
                throw;
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update-head")]
        public async Task<IActionResult> UpdateHeadOfDepartment([FromBody] UpdateHeadOfDepartment dto)
        {
            try
            {
                var result = await departmentService.UpdateHeadOfDepartment(dto);
                return Ok(new { Success = result });
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to update head of department");
                throw;
            }
        }
    }
}