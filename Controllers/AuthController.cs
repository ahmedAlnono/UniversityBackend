using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Services.Interfaces;

namespace University.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("register/doctor")]
        public async Task<ActionResult<AuthResponseDto>> RegisterDoctor(RegisterDoctorDto registerDto)
        {
            try
            {
                return Ok(await authService.RegisterDoctortAsync(registerDto));
            }
            catch (Exception)
            {
                return BadRequest("Doctor not created");
            }
        }
        [AllowAnonymous]
        [HttpPost("login/doctor")]
        public async Task<ActionResult<AuthResponseDto>> LoginDoctor(LoginDto login)
        {
            try
            {
                return Ok(await authService.LoginDoctorAsync(login));
            }
            catch (Exception)
            {
                return BadRequest("Doctor not found");
                throw;
            }
        }
        [AllowAnonymous]
        [HttpPost("login/student")]
        public async Task<ActionResult<AuthResponseDto>> LogingStudent(LoginDto dto)
        {
            try
            {
                return Ok(await authService.LoginStudentAsync(dto));
            }
            catch (System.Exception)
            {
                return BadRequest("fail to login student");
                throw;
            }
        }
        [AllowAnonymous]
        [HttpPost("register/student")]
        public async Task<ActionResult<AuthResponseDto>> RegisterStudent(RegisterDto registerDto)
        {
            try
            {
                return Ok(await authService.RegisterStudentAsync(registerDto));
            }
            catch (Exception)
            {
                return BadRequest("Student not created");
            }
        }

    }
}