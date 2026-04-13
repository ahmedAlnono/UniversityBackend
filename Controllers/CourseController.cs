using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Interfaces;

namespace University.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CourseController(
        ICourseService courseService,
        ILogger<CourseController> logger
    ) : ControllerBase
    {
        [Authorize(Roles = "Doctor,Admin")]
        [HttpPost()]
        public Task<int?> AddCourse([FromBody] CreateCourseDto dto)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var id = claims.ToList()[0].Value;
                return courseService.CreateCourseAsync(dto, int.Parse(id));
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to create new course");
                throw;
            }
        }
        [Authorize(Roles = "Doctor,Admin")]
        [HttpPut("")]
        public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseDto dto)
        {
            try
            {
                return Ok(await courseService.UpdateCourseAsync(dto));
            }
            catch (System.Exception)
            {
                return BadRequest("fail to update course");
                throw;
            }
        }


        [Authorize(Roles = "Doctor")]
        [HttpPost("course-material")]
        public async Task<IActionResult> AddCourseMaterial(CreateCourseMaterialDto dto)
        {
            try
            {
                return Ok(await courseService.CreateCourseMaterialAsync(dto, GetIdRole(User)));
            }
            catch (System.Exception)
            {
                return BadRequest("fail to create course material");
                throw;
            }
        }

        [Authorize("Student")]
        [HttpGet("student-courses/{id}")]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetAvilableCourses(int id)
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
                return Ok(courseService.SearchAvilableCoursesAsync(int.Parse(studentId)));
            }
            catch (System.Exception)
            {
                return BadRequest("cann't get student courses");
                throw;
            }
        }

        [Authorize(Roles ="Student")]
        [HttpGet("student/{courseId}")]
        public async Task<ActionResult> GetStudentCourseDetails(int courseId)
        {
            try
            {
                return Ok(await courseService.GetCourseDetailsForStudentAsync(courseId, GetIdRole(User)));
            }
            catch (System.Exception)
            {
                return BadRequest("course not get");
                throw;
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("doctor-courses")]
        public async Task<IActionResult> GetDoctorCourses()
        {
            try
            {
                return Ok(await courseService.GetDoctorCoursesAsync(GetIdRole(User)));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get doctor courses");
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("materials/doctor/{id}")]
        public async Task<ActionResult> GetDoctorCourseMaterials(int id)
        {
            try
            {
                var doctorId = GetIdRole(User);
                return Ok(await courseService.DoctorCourseMaterialsAsync(doctorId, id));
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to get doctor materials");
                throw;
            }
        }
        
        [Authorize(Roles = "Doctor")]
        [HttpGet("materials/doctor")]
        public async Task<ActionResult> GetAllDoctorCoursesMaterials()
        {
            try
            {
                return Ok(await courseService.AllDoctorCoursesMaterialsAsync(GetIdRole(User)));
            }
            catch (System.Exception)
            {
                logger.LogWarning("Cann't get course materials for doctor");
                throw;
            }
        }

       [Authorize(Roles ="Doctor")]
       [HttpDelete("material/{id}")]
       public async Task<ActionResult> DeleteMaterial(int id)
        {
            try
            {
                return Ok(await courseService.DeleteCourseMaterialAsync(id));
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to delete material with id {id}",id);
                throw;
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("materials/student/{id}")]
        public async Task<ActionResult> GetStudentCourseMaterials(int id)
        {
            try
            {
                var studentId = GetIdRole(User);
                return Ok(await courseService.StudentCourseMaterialsAsync(studentId, id));
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to get doctor materials");
                return BadRequest("fail to get doctor materials");
            }
        }

        [Authorize(Roles = "Student")]
        [HttpGet("avilable")]
        public async Task<ActionResult> GetAvilableCourses()
        {
            try
            {
                return Ok(await courseService.GetStudentAvilabeCourse(GetIdRole(User)));
            }
            catch (System.Exception)
            {
                logger.LogWarning("student with id {id} fail to get avilabe courses",GetIdRole(User));
                throw;
            }
        }

        [Authorize(Roles = "Student")]
        [HttpGet("avilable/semester")]
        public async Task<ActionResult> GetStudentAvilableCourseBySemester()
        {
            try
            {
                var studentId = GetIdRole(User);
                return Ok(await courseService.GetStudentAvilabeCourseInCurrentSemester(studentId));
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to get avialabel courses in current semester for student with id "+ GetIdRole(User));
                throw;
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

// namespace University.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class CourseController : ControllerBase
//     {
//         private readonly ICourseService _courseService;
//         private readonly ILogger<CourseController> _logger;

//         public CourseController(
//             ICourseService courseService,
//             ILogger<CourseController> logger)
//         {
//             _courseService = courseService;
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

//         // ==================== COURSE CRUD OPERATIONS ====================

//         [Authorize(Roles = "Doctor")]
//         [HttpPost("course")]
//         public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto dto)
//         {
//             try
//             {
//                 var doctorId = GetCurrentUserId();
//                 var result = await _courseService.CreateCourseAsync(dto, doctorId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Course created successfully",
//                     CourseId = result 
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to create course");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         [Authorize(Roles = "Doctor,Admin")]
//         [HttpPut("course")]
//         public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseDto dto)
//         {
//             try
//             {
//                 var result = await _courseService.UpdateCourseAsync(dto);
                
//                 if (result == false)
//                 {
//                     return NotFound(new { Success = false, Message = "Course not found" });
//                 }
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Course updated successfully" 
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to update course");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         [Authorize(Roles = "Admin")]
//         [HttpGet("courses")]
//         public async Task<IActionResult> GetAllCourses()
//         {
//             try
//             {
//                 var adminId = GetCurrentUserId();
//                 var result = await _courseService.GetAllCoursesAsync(adminId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result?.Count() ?? 0
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get all courses");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== COURSE MATERIALS ====================

//         [Authorize(Roles = "Doctor")]
//         [HttpPost("course-material")]
//         public async Task<IActionResult> CreateCourseMaterial([FromBody] CreateCourseMaterialDto dto)
//         {
//             try
//             {
//                 var doctorId = GetCurrentUserId();
//                 var result = await _courseService.CreateCourseMaterialAsync(dto, doctorId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "Course material created successfully",
//                     MaterialId = result 
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to create course material");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== DOCTOR COURSES ====================

//         [Authorize(Roles = "Doctor")]
//         [HttpGet("doctor-courses")]
//         public async Task<IActionResult> GetDoctorCourses()
//         {
//             try
//             {
//                 var doctorId = GetCurrentUserId();
//                 var result = await _courseService.GetDoctorCoursesAsync(doctorId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result?.Count() ?? 0
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get doctor courses");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         [Authorize(Roles = "Doctor")]
//         [HttpGet("doctor-courses/{doctorId}")]
//         public async Task<IActionResult> GetDoctorCoursesById(int doctorId)
//         {
//             try
//             {
//                 var currentUserId = GetCurrentUserId();
//                 var currentRole = GetCurrentUserRole();
                
//                 // Only admins can view other doctors' courses
//                 if (currentRole != "Admin" && currentUserId != doctorId)
//                 {
//                     return Forbid("You can only view your own courses");
//                 }
                
//                 var result = await _courseService.GetDoctorCoursesAsync(doctorId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result?.Count() ?? 0
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get doctor courses for doctor {DoctorId}", doctorId);
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== STUDENT COURSES (Available for Enrollment) ====================

//         [Authorize(Roles = "Student")]
//         [HttpGet("available-courses")]
//         public async Task<IActionResult> GetAvailableCourses()
//         {
//             try
//             {
//                 var studentId = GetCurrentUserId();
//                 var result = await _courseService.SearchAvilableCoursesAsync(studentId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result?.Count() ?? 0
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get available courses for student");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         [Authorize(Roles = "Student")]
//         [HttpGet("available-courses/{studentId}")]
//         public async Task<IActionResult> GetAvailableCoursesByStudentId(int studentId)
//         {
//             try
//             {
//                 var currentUserId = GetCurrentUserId();
//                 var currentRole = GetCurrentUserRole();
                
//                 // Students can only view their own available courses
//                 if (currentRole == "Student" && currentUserId != studentId)
//                 {
//                     return Forbid("You can only view your own available courses");
//                 }
                
//                 var result = await _courseService.SearchAvilableCoursesAsync(studentId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Data = result,
//                     Count = result?.Count() ?? 0
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get available courses for student {StudentId}", studentId);
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== COURSE SEARCH ====================

//         [Authorize(Roles = "Student,Doctor")]
//         [HttpGet("search")]
//         public async Task<IActionResult> SearchCourses([FromQuery] string searchTerm, [FromQuery] int? departmentId = null)
//         {
//             try
//             {
//                 // Note: You need to implement SearchCoursesAsync in your service
//                 // var result = await _courseService.SearchCoursesAsync(searchTerm, departmentId);
                
//                 // Temporary placeholder - replace with actual service call
//                 return Ok(new { Success = true, Message = "Search endpoint - implement SearchCoursesAsync in service" });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to search courses");
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== ADMIN OPERATIONS ====================

//         [Authorize(Roles = "Admin")]
//         [HttpPost("start-new-season/{departmentId}")]
//         public async Task<IActionResult> StartNewSeason(int departmentId)
//         {
//             try
//             {
//                 var adminId = GetCurrentUserId();
//                 var result = await _courseService.AdminStartNewSeason(departmentId, adminId);
                
//                 return Ok(new 
//                 { 
//                     Success = true, 
//                     Message = "New season started successfully",
//                     Result = result
//                 });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to start new season for department {DepartmentId}", departmentId);
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== GET COURSE BY ID ====================

//         [Authorize(Roles = "Admin,Doctor,Student")]
//         [HttpGet("{courseId}")]
//         public async Task<IActionResult> GetCourseById(int courseId)
//         {
//             try
//             {
//                 // Note: You need to implement GetCourseByIdAsync in your service
//                 // var result = await _courseService.GetCourseByIdAsync(courseId);
                
//                 // Temporary placeholder - replace with actual service call
//                 return Ok(new { Success = true, Message = "Get course by ID - implement GetCourseByIdAsync in service" });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get course {CourseId}", courseId);
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== DELETE COURSE ====================

//         [Authorize(Roles = "Admin")]
//         [HttpDelete("{courseId}")]
//         public async Task<IActionResult> DeleteCourse(int courseId)
//         {
//             try
//             {
//                 // Note: You need to implement DeleteCourseAsync in your service
//                 // var result = await _courseService.DeleteCourseAsync(courseId);
                
//                 // Temporary placeholder - replace with actual service call
//                 return Ok(new { Success = true, Message = "Delete course - implement DeleteCourseAsync in service" });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to delete course {CourseId}", courseId);
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }

//         // ==================== GET COURSE MATERIALS ====================

//         [Authorize(Roles = "Student,Doctor")]
//         [HttpGet("{courseId}/materials")]
//         public async Task<IActionResult> GetCourseMaterials(int courseId)
//         {
//             try
//             {
//                 // Note: You need to implement GetCourseMaterialsAsync in your service
//                 // var result = await _courseService.GetCourseMaterialsAsync(courseId);
                
//                 // Temporary placeholder - replace with actual service call
//                 return Ok(new { Success = true, Message = "Get course materials - implement GetCourseMaterialsAsync in service" });
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to get materials for course {CourseId}", courseId);
//                 return BadRequest(new { Success = false, Message = ex.Message });
//             }
//         }
//     }
// }

