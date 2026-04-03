using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AdminController(
        IAuthService authService,
        IFacultyService facultyService,
        IDepartmentService departmentService,
        IProgramModelService programModelService,
        IStudentService studentService,
        IDoctorService doctorService,
        ICourseService courseService
    ) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> CreateAdmin(CreateAdminDto createAdminDto)
        {
            try
            {
                return Ok(await authService.RegisterAdminAsync(createAdminDto));
            }
            catch (Exception)
            {
                return BadRequest("Cann't create new admin");
                throw;
            }
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> LoginAdmin(LoginDto login)
        {
            try
            {
                return Ok(await authService.LoginAdminAsync(login));
            }
            catch (System.Exception)
            {
                return BadRequest("Admin not logged in");
                throw;
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("faculty")]
        public async Task<ActionResult<int?>> CreateFaculty(CreateFacultyDto dto)
        {
            try
            {
                return Ok(await facultyService.CreateFacultyAsync(dto));
            }
            catch (Exception)
            {
                return BadRequest("Faculty not created");
                throw;
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("department")]
        public async Task<ActionResult<int?>> CreateDepartment(CreateDepartmentDto dto)
        {
            try
            {
                return Ok(await departmentService.CreateDepartmentAsync(dto));
            }
            catch (System.Exception)
            {
                return BadRequest("Department not create wrong department data");
                throw;
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("program")]
        public async Task<ActionResult<int?>> CreateProgram(CreateProgramModel dto)
        {
            try
            {
                return Ok(await programModelService.CreateProgramModelAsync(dto));
            }
            catch (System.Exception)
            {
                return BadRequest("Program not created");
                throw;
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("department/head")]
        public async Task<ActionResult<bool?>> UpdateHeadOfDepartment(UpdateHeadOfDepartment dto)
        {
            try
            {
                return Ok(await departmentService.UpdateHeadOfDepartment(dto));
            }
            catch (System.Exception)
            {
                return BadRequest("cann't update head of department");
                throw;
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("faculties")]
        public async Task<ActionResult<IEnumerable<Faculty>>> GetAllFaculties()
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(await facultyService.GetFacultiesAsync(int.Parse(id)));
            }
            catch (System.Exception)
            {
                return BadRequest("you are not admin");
                throw;
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("students")]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents([FromBody] StudentQueryParameters dto)
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(studentService.GetAllStudentsAsync(dto));
            }
            catch (System.Exception)
            {
                return BadRequest("you are not able to do this");
                throw;
            }
        }
   

        [Authorize(Roles = "Admin")]
        [HttpGet("departments")]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(await departmentService.GetAllDepartmentsAsync(int.Parse(id)));
            }
            catch (System.Exception)
            {
                return BadRequest("you are not able to do this");
                throw;
            }
        }
   
   
        [Authorize(Roles = "Admin")]
        [HttpGet("programs")]
        public async Task<ActionResult<IEnumerable<Student>>> GetPrograms()
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(await programModelService.GetAllProgramesAsync(int.Parse(id)));
            }
            catch (System.Exception)
            {
                return BadRequest("you are not able to do this");
                throw;
            }
        }
   
        [Authorize(Roles = "Admin")]
        [HttpGet("doctors")]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetDoctors()
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(await doctorService.GetAllDoctorsAsync(int.Parse(id)));
            }
            catch (System.Exception)
            {
                return BadRequest("you are not admin");
                throw;
            }
        }
    
        [Authorize(Roles = "Admin")]
        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardDto>> GetDashboardData()
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                var adminId = int.Parse(id);
                return Ok(new DashboardDto
                {
                    Departments = await departmentService.GetAllDepartmentsAsync(adminId),
                    Programs = await programModelService.GetAllProgramesAsync(adminId),
                    Doctors = await doctorService.GetAllDoctorsAsync(adminId),
                    Faculties = await facultyService.GetFacultiesAsync(adminId)
                });
            }
            catch (System.Exception)
            {
                return BadRequest("unable to get dashboard data");   
                throw;
            }
        }
    
        [Authorize(Roles = "Admin")]
        [HttpPatch("faculty/dean")]
        public async Task<ActionResult<bool>> UpdateDean([FromBody] UpdateDeanDto dto)
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(await facultyService.UpdateDeanAsync(int.Parse(id), dto));
            }
            catch (System.Exception)
            {
                return BadRequest("you are not allow to update dean");
                throw;
            }
        }
    
        [Authorize(Roles = "Admin")]
        [HttpGet("statistics")]
        public async Task<ActionResult<GeneralStatistic>> GetStatisticsAsync()
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(await facultyService.GetGeneralStatisticsAsync(int.Parse(id)));
            }
            catch (System.Exception)
            {
                return BadRequest("you are not admin");
                throw;
            }
        }
    
        [Authorize(Roles ="Admin")]
        [HttpPost("department/{departmentId}/session")]
        public async Task<ActionResult<bool?>> StartSession(int departmentId)
        {
            try
            {
                var id = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                }).ToList()[0].Value;
                return Ok(await courseService.AdminStartNewSeason(departmentId,int.Parse(id)));
            }
            catch (System.Exception)
            {
                return BadRequest("fail to start new session");
                throw;
            }
        }
    }

}