using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Services.Interfaces;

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
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetStudentDetails(int id)
        {
            try
            {
                var currentUserId = GetIdRole(User);
                var currentRole = GetUserRole(User);

                // Students can only view their own details
                if (currentRole == "Student" && currentUserId != id)
                {
                    return Forbid("You can only view your own details");
                }
                return Ok(await studentService.GetStudentDetailsAsync(id));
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

                return Ok(new
                {
                    Success = true,
                    Message = "Student updated successfully",
                    Data = result
                });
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
        [HttpGet("{id}/statistics")]
        public async Task<IActionResult> GetStudentStatistics(int id)
        {
            try
            {
                var currentUserId = GetIdRole(User);
                var currentRole = GetUserRole(User);

                // Students can only view their own statistics
                if (currentRole == "Student" && currentUserId != id)
                {
                    return Forbid("You can only view your own statistics");
                }

                var result = await studentService.GetStudentStatisticsAsync(id);

                return Ok(new { Success = true, Data = result });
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
                var result = await studentService.GetUpcomingExamsAsync(studentId, daysAhead);

                return Ok(new
                {
                    Success = true,
                    Data = result,
                    Count = result.Count(),
                    DaysAhead = daysAhead
                });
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


// namespace University.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class StudentController : ControllerBase
//     {
//         private readonly IStudentService _studentService;
//         private readonly ILogger<StudentController> _logger;

//         public StudentController(
//             IStudentService studentService,
//             ILogger<StudentController> logger)
//         {
//             _studentService = studentService;
//             _logger = logger;
//         }

//         // Helper method to get current user ID from claims
//         private int GetCurrentUserId()
//         {
//             var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
//                               ?? User.FindFirst("sub")?.Value
//                               ?? User.FindFirst("id")?.Value
//                               ?? User.FindFirst("UserId")?.Value;

//             if (string.IsNullOrEmpty(userIdClaim))
//                 throw new UnauthorizedAccessException("User ID not found in token");

//             if (!int.TryParse(userIdClaim, out int userId))
//                 throw new UnauthorizedAccessException("Invalid user ID format");

//             return userId;
//         }

//         // Helper method to get current user role
//         private string GetCurrentUserRole()
//         {
//             var role = User.FindFirst(ClaimTypes.Role)?.Value
//                        ?? User.FindFirst("role")?.Value
//                        ?? User.FindFirst("roles")?.Value;

//             if (string.IsNullOrEmpty(role))
//                 throw new UnauthorizedAccessException("User role not found in token");

//             return role;
//         }

//         // ==================== CREATE STUDENT ====================

//         [Authorize(Roles = "Doctor")]
//         [HttpPost]
//         public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto dto)
//         {
//             try
//             {
//                 var doctorId = GetCurrentUserId();
//                 var result = await _studentService.CreateStudentAsync(dto, doctorId);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Student created successfully",
//                     Data = result 
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to create student");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== GET STUDENT BY ID ====================

//         [Authorize(Roles = "Admin,Doctor,Student")]
//         [HttpGet("{id}")]
//         public async Task<IActionResult> GetStudentById(int id)
//         {
//             try
//             {
//                 var currentUserId = GetCurrentUserId();
//                 var currentRole = GetCurrentUserRole();

//                 // Students can only view their own profile
//                 if (currentRole == "Student" && currentUserId != id)
//                 {
//                     return Forbid("You can only view your own profile");
//                 }

//                 var result = await _studentService.GetStudentByIdAsync(id);

//                 return Ok(new { Success = true, Data = result });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get student by ID {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== GET STUDENT DETAILS ====================

//         [Authorize(Roles = "Admin,Doctor,Student")]
//         [HttpGet("{id}/details")]
//         public async Task<IActionResult> GetStudentDetails(int id)
//         {
//             try
//             {
//                 var currentUserId = GetCurrentUserId();
//                 var currentRole = GetCurrentUserRole();

//                 // Students can only view their own details
//                 if (currentRole == "Student" && currentUserId != id)
//                 {
//                     return Forbid("You can only view your own details");
//                 }

//                 var result = await _studentService.GetStudentDetailsAsync(id);

//                 return Ok(new { Success = true, Data = result });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get student details for ID {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== UPDATE STUDENT ====================

//         [Authorize(Roles = "Admin,Doctor,Student")]
//         [HttpPut("{id}")]
//         public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentDto dto)
//         {
//             try
//             {
//                 var currentUserId = GetCurrentUserId();
//                 var currentRole = GetCurrentUserRole();

//                 var result = await _studentService.UpdateStudentAsync(id, dto, currentUserId, currentRole);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Student updated successfully",
//                     Data = result 
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (UnauthorizedAccessException ex)
//             {
//                 return Forbid(ex.Message);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to update student {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== GET ALL STUDENTS (with pagination) ====================

//         [Authorize(Roles = "Admin,Doctor")]
//         [HttpGet]
//         public async Task<IActionResult> GetAllStudents([FromQuery] StudentQueryParameters parameters)
//         {
//             try
//             {
//                 var result = await _studentService.GetAllStudentsAsync(parameters);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result.Items,
//                     Pagination = new
//                     {
//                         PageNumber = parameters.PageNumber,
//                         PageSize = parameters.PageSize,
//                         TotalCount = result.TotalCount,
//                         TotalPages = result.TotalPages,
//                         HasPrevious = parameters.PageNumber > 1,
//                         HasNext = parameters.PageNumber < result.TotalPages
//                     }
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get all students");
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== GET STUDENTS BY DEPARTMENT ====================

//         [Authorize(Roles = "Admin,Doctor")]
//         [HttpGet("department/{departmentId}")]
//         public async Task<IActionResult> GetStudentsByDepartment(int departmentId)
//         {
//             try
//             {
//                 var currentUserId = GetCurrentUserId();
//                 var currentRole = GetCurrentUserRole();

//                 // Doctors can only view their own department's students
//                 if (currentRole == "Doctor")
//                 {
//                     var doctor = await _studentService.GetDoctorByIdAsync(currentUserId);
//                     if (doctor?.DepartmentId != departmentId)
//                     {
//                         return Forbid("You can only view students in your department");
//                     }
//                 }

//                 var result = await _studentService.GetStudentsByDepartmentAsync(departmentId);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result.Count()
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get students for department {DepartmentId}", departmentId);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== GET STUDENTS BY PROGRAM ====================

//         [Authorize(Roles = "Admin,Doctor")]
//         [HttpGet("program/{programId}")]
//         public async Task<IActionResult> GetStudentsByProgram(int programId)
//         {
//             try
//             {
//                 var result = await _studentService.GetStudentsByProgramAsync(programId);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result.Count()
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get students for program {ProgramId}", programId);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== DELETE STUDENT (Soft Delete) ====================

//         [Authorize(Roles = "Admin")]
//         [HttpDelete("{id}")]
//         public async Task<IActionResult> DeleteStudent(int id)
//         {
//             try
//             {
//                 var adminId = GetCurrentUserId();
//                 var result = await _studentService.DeleteStudentAsync(id, adminId);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Student deactivated successfully" 
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (UnauthorizedAccessException ex)
//             {
//                 return Forbid(ex.Message);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to delete student {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== HARD DELETE STUDENT ====================

//         [Authorize(Roles = "Admin")]
//         [HttpDelete("{id}/permanent")]
//         public async Task<IActionResult> HardDeleteStudent(int id)
//         {
//             try
//             {
//                 var adminId = GetCurrentUserId();
//                 var result = await _studentService.HardDeleteStudentAsync(id, adminId);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Student permanently deleted" 
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (UnauthorizedAccessException ex)
//             {
//                 return Forbid(ex.Message);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to hard delete student {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== CHANGE PASSWORD ====================

//         [Authorize(Roles = "Student")]
//         [HttpPost("change-password")]
//         public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
//         {
//             try
//             {
//                 var studentId = GetCurrentUserId();
//                 var result = await _studentService.ChangePasswordAsync(studentId, dto.CurrentPassword, dto.NewPassword);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Password changed successfully" 
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (UnauthorizedAccessException ex)
//             {
//                 return Unauthorized(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to change password for student");
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== RESET PASSWORD (Admin) ====================

//         [Authorize(Roles = "Admin")]
//         [HttpPost("{id}/reset-password")]
//         public async Task<IActionResult> ResetPassword(int id)
//         {
//             try
//             {
//                 var adminId = GetCurrentUserId();
//                 var newPassword = await _studentService.ResetPasswordAsync(id, adminId);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Password reset successfully",
//                     NewPassword = newPassword 
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (UnauthorizedAccessException ex)
//             {
//                 return Forbid(ex.Message);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to reset password for student {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== GET STUDENT STATISTICS ====================

//         [Authorize(Roles = "Admin,Doctor,Student")]
//         [HttpGet("{id}/statistics")]
//         public async Task<IActionResult> GetStudentStatistics(int id)
//         {
//             try
//             {
//                 var currentUserId = GetCurrentUserId();
//                 var currentRole = GetCurrentUserRole();

//                 // Students can only view their own statistics
//                 if (currentRole == "Student" && currentUserId != id)
//                 {
//                     return Forbid("You can only view your own statistics");
//                 }

//                 var result = await _studentService.GetStudentStatisticsAsync(id);

//                 return Ok(new { Success = true, Data = result });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get statistics for student {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== SEARCH STUDENTS ====================

//         [Authorize(Roles = "Admin,Doctor")]
//         [HttpGet("search")]
//         public async Task<IActionResult> SearchStudents([FromQuery] string searchTerm, [FromQuery] int? departmentId = null)
//         {
//             try
//             {
//                 var result = await _studentService.SearchStudentsAsync(searchTerm, departmentId);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result.Count()
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to search students");
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== GET STUDENT BY EMAIL (Login) ====================

//         [HttpPost("login/email")]
//         public async Task<IActionResult> LoginByEmail([FromBody] GetStudentDto dto)
//         {
//             try
//             {
//                 var result = await _studentService.GetStudentByEmailAsync(dto);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Login successful",
//                     Data = result 
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to login student by email");
//                 return Unauthorized(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== GET STUDENT BY STUDENT NUMBER (Login) ====================

//         [HttpPost("login/student-number")]
//         public async Task<IActionResult> LoginByStudentNumber([FromBody] GetStudentDto dto)
//         {
//             try
//             {
//                 var result = await _studentService.GetStudentByStudentNumberAsync(dto);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Login successful",
//                     Data = result 
//                 });
//             }
//             catch (KeyNotFoundException ex)
//             {
//                 return NotFound(new { Success = false, Message = ex.Message });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to login student by student number");
//                 return Unauthorized(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== GET MY PROFILE (Current Student) ====================

//         [Authorize(Roles = "Student")]
//         [HttpGet("me")]
//         public async Task<IActionResult> GetMyProfile()
//         {
//             try
//             {
//                 var studentId = GetCurrentUserId();
//                 var result = await _studentService.GetStudentDetailsAsync(studentId);

//                 return Ok(new { Success = true, Data = result });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get current student profile");
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }

//         // ==================== UPDATE GPA (Internal - Called by Enrollment Service) ====================

//         [Authorize(Roles = "Admin,Doctor")]
//         [HttpPut("{id}/update-gpa")]
//         public async Task<IActionResult> UpdateStudentGPA(int id)
//         {
//             try
//             {
//                 var result = await _studentService.UpdateStudentGPAAsync(id);

//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "GPA updated successfully",
//                     Updated = result
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to update GPA for student {StudentId}", id);
//                 return StatusCode(500, new { Success = false, Message = "An error occurred" });
//             }
//         }
//     }
// }

