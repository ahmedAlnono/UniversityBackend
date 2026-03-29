using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using University.Data;
using University.DTOs;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class FacultyService(
        AppDbContext context,
        ILogger<FacultyService> logger,
        IMemoryCache memoryCache
    ) : IFacultyService
    {
        private const string FACULTIES_CACHE_KEY = "all_faculties";
        private const string FACULTIES_CACHE_KEY_PREFIX = "faculty_";
        private const int CACHE_DURATION_MINUTES = 30;

        public async Task<int?> CreateFacultyAsync(CreateFacultyDto dto)
        {
            try
            {

                if (await context.Faculties.AnyAsync(f => f.Name == dto.Name))
                {
                    throw new Exception("Faculty allready exist");
                }
                var dean = await context.Doctors.FirstOrDefaultAsync(d => d.Id == dto.DeanId) ?? throw new Exception("Doctor not exist");
                var faculty = new Faculty
                {
                    Name = dto.Name,
                    Code = dto.Code,
                    Description = dto.Description,
                    DeanId = dto.DeanId,
                    Location = dto.Location,
                    ContactEmail = dean.Email,
                    ContactPhone = dean.PhoneNumber
                };
                context.Faculties.Add(faculty);
                await context.SaveChangesAsync();
                return faculty.Id;
            }
            catch (Exception)
            {
                logger.LogWarning("Try Create new Faculty and it's not work");
                throw;
            }
        }

        public async Task<IEnumerable<Faculty>?> GetFacultiesAsync(int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("Admin not found");
                }
                if(memoryCache.TryGetValue(FACULTIES_CACHE_KEY, out IEnumerable<Faculty>? cachedFaculties))
                {
                    if(cachedFaculties is not null)
                    {
                        logger.LogInformation("return faculties for cache");
                        return cachedFaculties;
                    }
                }
                var faculties = await context.Faculties
                .ToListAsync();
                memoryCache.Set(FACULTIES_CACHE_KEY, faculties, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
                return faculties;
            }
            catch (System.Exception)
            {
                logger.LogError("Admin unable to get all Faculties");
                throw;
            }
        }

        public async Task<bool> UpdateDeanAsync(int adminId, UpdateDeanDto dto)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                if (!await context.Doctors.AnyAsync(d => d.Id == dto.DeanId && d.IsActive))
                {
                    throw new Exception("doctor not allowed to be dean");
                }
                var faculty = await context.Faculties
                .FirstOrDefaultAsync(f => f.Id == dto.FacultyId)
                ?? throw new Exception("faculty not found");
                faculty.DeanId = dto.DeanId;
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to update dean");
                throw;
            }
        }

        public async Task<bool> UpdateFacultyAsync(UpdateFacultyDto dto, int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                var faculty = await context.Faculties
                .FirstOrDefaultAsync(f => f.Id == dto.Id)
                ?? throw new Exception("Faculty not found");
                faculty.Name = dto.Name;
                faculty.Code = dto.Code;
                faculty.Description = dto.Description;
                faculty.ContactEmail = dto.ContactEmail;
                faculty.ContactPhone = dto.ContactPhone;
                faculty.Location = dto.Location;
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to update faculty with id" + dto.Id);
                throw;
            }
        }

        public async Task<GeneralStatistic> GetGeneralStatisticsAsync(int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                return new GeneralStatistic
                {
                    FacultiesCount = await context.Faculties.CountAsync(),
                    DepartmentsCount = await context.Departments.CountAsync(),
                    ProgramsCount = await context.Departments.CountAsync()
                };
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to get general statistics");
                throw;
            }
        }
    }
}