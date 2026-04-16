using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Interfaces;

namespace University.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class StudentController(
        IStudentService studentService,
        IEnrollmentService enrollmentService
    ) : ControllerBase
    {
        [Authorize(Roles = "Doctor")]
        [HttpPost]
        public async Task<ActionResult<StudentDto>> CreateStudent([FromBody] CreateStudentDto dto)
        {
            try
            {
                return Ok(await studentService.CreateStudentAsync(dto, GetIdRole(User)));
            }
            catch (System.Exception)
            {
                return BadRequest("Uesr not created");
                throw;
            }
        }

        [Authorize(Roles = "Student,Doctor,Admin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudentById(int id)
        {
            try
            {
                int Id = GetIdRole(User);
                if (GetUserRole(User) == "Student" && Id != id)
                {
                    return BadRequest("you can just show your profile");
                }
                return Ok(await studentService.GetStudentByIdAsync(Id));
            }
            catch (System.Exception)
            {
                return BadRequest("Cann't get this student by Id");
                throw;
            }
        }

        [AllowAnonymous]
        [HttpGet("email")]
        public async Task<ActionResult<StudentDto>> GetStudentByEmail(GetStudentDto dto)
        {
            try
            {
                return Ok(await studentService.GetStudentByEmailAsync(dto));
            }
            catch (System.Exception)
            {
                return BadRequest("Unable to get student");
                throw;
            }
        }

        [AllowAnonymous]
        [HttpGet("number")]
        public async Task<ActionResult<StudentDto>> GetStudentByNumber(GetStudentDto dto)
        {
            try
            {
                return Ok(await studentService.GetStudentByStudentNumberAsync(dto));
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        [Authorize(Roles = "Admin,Doctor,Student")]
        [HttpGet("details")]
        public async Task<IActionResult> GetStudentDetails(int id)
        {
            try
            {
                var currentUserId = GetIdRole(User);
                var currentRole = GetUserRole(User);

                return Ok(await studentService.GetStudentDetailsAsync(currentUserId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin,Doctor,Student")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentDto dto)
        {
            try
            {
                var currentUserId = GetIdRole(User);
                var currentRole = GetUserRole(User);

                var result = await studentService.UpdateStudentAsync(id, dto, currentUserId, currentRole);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpGet]
        public async Task<IActionResult> GetAllStudents([FromQuery] StudentQueryParameters parameters)
        {
            try
            {
                var result = await studentService.GetAllStudentsAsync(parameters);

                return Ok(new
                {
                    Success = true,
                    Data = result.Items,
                    Pagination = new
                    {
                        PageNumber = parameters.PageNumber,
                        PageSize = parameters.PageSize,
                        TotalCount = result.TotalCount,
                        TotalPages = result.TotalPages,
                        HasPrevious = parameters.PageNumber > 1,
                        HasNext = parameters.PageNumber < result.TotalPages
                    }
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpGet("department/{departmentId}")]
        public async Task<IActionResult> GetStudentsByDepartment(int departmentId)
        {
            try
            {
                var currentUserId = GetIdRole(User);
                var currentRole = GetUserRole(User);

                // Doctors can only view their own department's students
                return Ok(await studentService.GetStudentsByDepartmentAsync(departmentId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpGet("program/{programId}")]
        public async Task<IActionResult> GetStudentsByProgram(int programId)
        {
            try
            {
                return Ok(await studentService.GetStudentsByProgramAsync(programId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("activate/{studentId}")]
        public async Task<ActionResult<bool?>> DoctorActivateStudentAsync(int studentId)
        {
            try
            {
                return Ok(await studentService.DoctorActivateStudentAsync(GetIdRole(User), studentId));
            }
            catch (System.Exception)
            {
                return BadRequest("student not activated");
                throw;
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("activate/{studentId}/admin")]
        public async Task<ActionResult<bool?>> AdminActivateStudentAsync(int studentId)
        {
            try
            {
                return Ok(await studentService.AdminActivateStudentAsync(GetIdRole(User), studentId));
            }
            catch (System.Exception)
            {
                return BadRequest("student not activated");
                throw;
            }
        }

        [Authorize(Roles = "Admin,Doctor,Student")]
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStudentStatistics(int id)
        {
            try
            {
                var currentUserId = GetIdRole(User);
                var currentRole = GetUserRole(User);

                var result = await studentService.GetStudentStatisticsAsync(currentUserId);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
            }
        }


        [Authorize(Roles = "Student,Doctor,Admin")]
        [HttpGet("{id}/courses")]
        public async Task<ActionResult<IEnumerable<CourseSummaryDto>>> GetStudentCourses(int id)
        {
            try
            {
                var role = GetUserRole(User);
                if (role == "Student" && GetIdRole(User) != id)
                {
                    return BadRequest("you cann't show athor students enrollments");
                }
                return Ok(await enrollmentService.GetEnrollmentsByStudentIdAsync(id));
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        // Add to StudentController
        [Authorize(Roles = "Student")]
        [HttpGet("upcoming-exams")]
        public async Task<IActionResult> GetMyUpcomingExams([FromQuery] int daysAhead = 30)
        {
            try
            {
                var studentId = GetIdRole(User);

                return Ok(await studentService.GetUpcomingExamsAsync(studentId, daysAhead));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred" });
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
