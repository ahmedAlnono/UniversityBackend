using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using University.Data;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class DepartmentServices(
        AppDbContext context,
        ILogger<DepartmentServices> logger,
        IMemoryCache memoryCache
    ) : IDepartmentService
    {
        private const string DEPARTMENTS_CACHE_KEY = "all_departments";
        private const string DEPARTMENT_CACHE_KEY_PREFIX = "department_";
        private const int CACHE_DURATION_MINUTES = 30;

        public async Task<int?> CreateDepartmentAsync(CreateDepartmentDto dto)
        {
            try
            {
                // Check if department already exists
                if (await context.Departments.AnyAsync(d => d.Name == dto.Name || d.Code == dto.Code))
                {
                    logger.LogWarning("Attempt to create department with existing name: {Name} or code: {Code}", dto.Name, dto.Code);
                    throw new Exception("Department already exists");
                }

                // Validate doctor exists and is not already head of another department
                var doctor = await context.Doctors
                    .FirstOrDefaultAsync(d => d.Id == dto.HeadOfDepartmentId)
                    ?? throw new Exception("Doctor not found");

                if (doctor.IsHeadOfDepartment)
                {
                    throw new Exception("Doctor is already head of another department");
                }

                // Create new department
                var department = new Department
                {
                    Name = dto.Name,
                    Code = dto.Code,
                    Description = dto.Description,
                    HeadOfDepartmentId = dto.HeadOfDepartmentId,
                    FacultyId = dto.FacultyId,
                    EstablishedDate = dto.EstablishedDate,
                    // MinPersentage = dto.MinPersentage,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Mark doctor as head of department
                doctor.IsHeadOfDepartment = true;

                context.Departments.Add(department);
                await context.SaveChangesAsync();

                // Invalidate cache
                InvalidateDepartmentCache();

                logger.LogInformation("Department created successfully: {Name} (ID: {Id})", department.Name, department.Id);
                return department.Id;
            }
            catch (Exception)
            {
                logger.LogError("Error creating department");
                throw;
            }
        }

        public async Task<bool?> UpdateDepartmentAsync(UpdateDepartmentDto dto, int headOfDepartmentId)
        {
            try
            {
                var department = await context.Departments
                    .FirstOrDefaultAsync(d => d.HeadOfDepartmentId == headOfDepartmentId)
                    ?? throw new Exception("Department not found");

                // Track changes
                bool hasChanges = false;

                if (!string.IsNullOrEmpty(dto.Name) && department.Name != dto.Name)
                {
                    department.Name = dto.Name;
                    hasChanges = true;
                }

                if (!string.IsNullOrEmpty(dto.Description) && department.Description != dto.Description)
                {
                    department.Description = dto.Description;
                    hasChanges = true;
                }

                if (dto.FacultyId != 0 && department.FacultyId != dto.FacultyId)
                {
                    department.FacultyId = dto.FacultyId;
                    hasChanges = true;
                }

                if (hasChanges)
                {
                    department.UpdatedAt = DateTime.UtcNow;
                    await context.SaveChangesAsync();

                    // Invalidate specific department cache
                    InvalidateDepartmentCache(department.Id);

                    logger.LogInformation("Department updated successfully: {Name} (ID: {Id})", department.Name, department.Id);
                }

                return true;
            }
            catch (Exception)
            {
                logger.LogError("Error updating department");
                throw;
            }
        }

        public async Task<bool?> UpdateHeadOfDepartment(UpdateHeadOfDepartment dto)
        {
            try
            {
                var department = await context.Departments
                    .Include(d => d.HeadOfDepartment)
                    .FirstOrDefaultAsync(d => d.Id == dto.DepartmentId)
                    ?? throw new Exception("Department not found");

                // Get the new head doctor
                var newHead = await context.Doctors
                    .FirstOrDefaultAsync(d => d.Id == dto.HeadOfDepartmentId)
                    ?? throw new Exception("Doctor not found");

                // Check if new head is already heading another department
                if (newHead.IsHeadOfDepartment && department.HeadOfDepartmentId != dto.HeadOfDepartmentId)
                {
                    throw new Exception("Doctor is already head of another department");
                }

                // Remove head status from current head if exists
                if (department.HeadOfDepartmentId != 0)
                {
                    var currentHead = await context.Doctors
                        .FirstOrDefaultAsync(d => d.Id == department.HeadOfDepartmentId);
                    if (currentHead != null)
                    {
                        currentHead.IsHeadOfDepartment = false;
                    }
                }

                // Update department
                department.HeadOfDepartmentId = dto.HeadOfDepartmentId;
                department.UpdatedAt = DateTime.UtcNow;

                // Set new head status
                newHead.IsHeadOfDepartment = true;

                await context.SaveChangesAsync();

                // Invalidate cache
                InvalidateDepartmentCache(department.Id);

                logger.LogInformation("Head of department updated: Department {DeptId} now has head {HeadId}",
                    department.Id, dto.HeadOfDepartmentId);

                return true;
            }
            catch (Exception)
            {
                logger.LogError("Error updating head of department");
                throw;
            }
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync(int adminId)
        {
            try
            {
                // Check if admin exists
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("You are not authorized to perform this action");
                }

                // Try to get from cache
                if (memoryCache.TryGetValue(DEPARTMENTS_CACHE_KEY, out IEnumerable<Department>? cachedDepartments))
                {
                    if (cachedDepartments is not null)
                    {
                    logger.LogInformation("Returning departments from cache");
                        return cachedDepartments;
                    }
                }

                // Get from database
                var departments = await context.Departments
                    .Include(d => d.Faculty)
                    .Include(d => d.HeadOfDepartment)
                    .Include(d => d.Programs)
                    .Include(d => d.Doctors)
                    .OrderBy(d => d.Name)
                    .ToListAsync();

                // Cache the result
                memoryCache.Set(DEPARTMENTS_CACHE_KEY, departments, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));

                logger.LogInformation("Returning {Count} departments from database", departments.Count);
                return departments;
            }
            catch (Exception)
            {
                logger.LogError("Error getting all departments");
                throw;
            }
        }

        public async Task<Department?> GetDepartmentByIdAsync(int departmentId, int adminId)
        {
            try
            {
                // Check if admin exists
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("You are not authorized to perform this action");
                }

                // Try to get from cache
                string cacheKey = $"{DEPARTMENT_CACHE_KEY_PREFIX}{departmentId}";
                if (memoryCache.TryGetValue(cacheKey, out Department? cachedDepartment))
                {
                    logger.LogInformation("Returning department {Id} from cache", departmentId);
                    return cachedDepartment;
                }

                // Get from database
                var department = await context.Departments
                    .Include(d => d.Faculty)
                    .Include(d => d.HeadOfDepartment)
                    .Include(d => d.Programs)
                    .Include(d => d.Doctors)
                    .Include(d => d.Courses)
                    .FirstOrDefaultAsync(d => d.Id == departmentId);

                if (department != null)
                {
                    // Cache the result
                    memoryCache.Set(cacheKey, department, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
                }

                return department;
            }
            catch (Exception)
            {
                logger.LogError("Error getting department by ID: {DepartmentId}", departmentId);
                throw;
            }
        }

        public async Task<IEnumerable<Department>> GetDepartmentsByFacultyAsync(int facultyId, int adminId)
        {
            try
            {
                // Check if admin exists
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("You are not authorized to perform this action");
                }

                var departments = await context.Departments
                    .Where(d => d.FacultyId == facultyId)
                    .Include(d => d.HeadOfDepartment)
                    .Include(d => d.Programs)
                    .OrderBy(d => d.Name)
                    .ToListAsync();

                return departments;
            }
            catch (Exception)
            {
                logger.LogError("Error getting departments by faculty: {FacultyId}", facultyId);
                throw;
            }
        }

        public async Task<bool> DeleteDepartmentAsync(int departmentId, int adminId)
        {
            try
            {
                // Check if admin exists
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("You are not authorized to perform this action");
                }

                var department = await context.Departments
                    .Include(d => d.Programs)
                    .Include(d => d.Doctors)
                    .Include(d => d.Courses)
                    .FirstOrDefaultAsync(d => d.Id == departmentId)
                    ?? throw new Exception("Department not found");
                if (department.Programs is null || department.Doctors is null || department.Courses is null)
                {
                    throw new Exception("null reference in department");
                }

                // Check if department has associated data
                if (department.Programs.Count != 0 || department.Doctors.Count != 0 || department.Courses.Count != 0)
                {
                    throw new Exception("Cannot delete department with associated programs, doctors, or courses");
                }

                // Remove head status from the head doctor
                if (department.HeadOfDepartmentId != 0)
                {
                    var headDoctor = await context.Doctors
                        .FirstOrDefaultAsync(d => d.Id == department.HeadOfDepartmentId);
                    if (headDoctor != null)
                    {
                        headDoctor.IsHeadOfDepartment = false;
                    }
                }

                context.Departments.Remove(department);
                await context.SaveChangesAsync();

                // Invalidate cache
                InvalidateDepartmentCache(departmentId);

                logger.LogInformation("Department deleted successfully: {Name} (ID: {Id})", department.Name, department.Id);
                return true;
            }
            catch (Exception)
            {
                logger.LogError("Error deleting department: {DepartmentId}", departmentId);
                throw;
            }
        }

        public async Task<int> GetDepartmentCountAsync(int adminId)
        {
            try
            {
                // Check if admin exists
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("You are not authorized to perform this action");
                }

                return await context.Departments.CountAsync();
            }
            catch (Exception)
            {
                logger.LogError("Error getting department count");
                throw;
            }
        }

        public async Task<bool> DepartmentExistsAsync(int departmentId)
        {
            try
            {
                return await context.Departments.AnyAsync(d => d.Id == departmentId);
            }
            catch (Exception)
            {
                logger.LogError("Error checking if department exists: {DepartmentId}", departmentId);
                throw;
            }
        }

        // Cache management methods
        private void InvalidateDepartmentCache(int? departmentId = null)
        {
            // Remove the main cache
            memoryCache.Remove(DEPARTMENTS_CACHE_KEY);

            // Remove specific department cache if ID provided
            if (departmentId.HasValue)
            {
                string cacheKey = $"{DEPARTMENT_CACHE_KEY_PREFIX}{departmentId.Value}";
                memoryCache.Remove(cacheKey);
            }
        }
    }
}