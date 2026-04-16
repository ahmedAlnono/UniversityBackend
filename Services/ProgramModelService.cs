using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using University.Data;
using University.DTOs;
using University.Models;
using University.Interfaces;
using AutoMapper.Internal;

namespace University.Services
{
    public class ProgramModelService(
        AppDbContext context,
        ILogger<ProgramModelService> logger,
        IMemoryCache memoryCache
    ) : IProgramModelService
    {
        private const string PROGRAMS_CACHE_KEY = "all_programs";
        private const string PROGRAM_CACHE_KEY_PREFIX = "program_";
        private const string HEAD_PROGRAMS_CACHE_KEY_PREFIX = "head_program_";

        private const int CACHE_DURATION_MINUTES = 30;

        public async Task<int?> CreateProgramModelAsync(CreateProgramModel dto)
        {
            try
            {

                if (await context.Programms.AnyAsync(f => f.Name == dto.Name))
                {
                    throw new Exception("Program allready exist");
                }
                if (!await context.Departments.AnyAsync(d => d.Id == dto.DepartmentId))
                {
                    throw new Exception("Department not found");
                }
                var program = new ProgramModel
                {
                    Name = dto.Name,
                    Code = dto.Code,
                    Description = dto.Description,
                    DurationInYears = dto.DurationInYears,
                    TotalCredits = dto.TotalCredits,
                    DegreeType = dto.DegreeType,
                    DepartmentId = dto.DepartmentId,
                };
                context.Programms.Add(program);
                await context.SaveChangesAsync();
                return program.Id;
            }
            catch (Exception)
            {
                logger.LogWarning("Try Create new Faculty and it's not work");
                throw;
            }
        }

        public async Task<IEnumerable<ProgramModel>> GetAllProgramesAsync(int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("Admin not found");
                }
                if (memoryCache.TryGetValue(PROGRAMS_CACHE_KEY, out IEnumerable<ProgramModel>? cachePrograms))
                {
                    if (cachePrograms is not null)
                    {
                        logger.LogInformation("get programs from cache");
                        return cachePrograms;
                    }
                }
                var programs = await context.Programms
                .ToListAsync();
                memoryCache.Set(PROGRAMS_CACHE_KEY, programs);
                return programs;
            }
            catch (System.Exception)
            {
                logger.LogError("Admin unable to get all programs");
                throw;
            }
        }

        public async Task<bool?> UpdateProgramAsync(UpdateProgramModel dto, int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                var program = await context.Programms
                .FirstOrDefaultAsync(p => p.Id == dto.ProgramId)
                ?? throw new Exception("program not found");
                program.TotalCredits = dto.TotalCredits;
                program.DegreeType = dto.DegreeType;
                program.DepartmentId = dto.DepartmentId;
                program.IsActive = dto.IsActive;
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to update program with id {ProgramId}", dto.ProgramId);
                throw;
            }
        }

        public async Task<ProgramModel?> GetProgramModelAsync(int programId, int adminId)
        {
            try
            {
                if (!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                string cacheKey = $"{PROGRAM_CACHE_KEY_PREFIX}{programId}";
                if (memoryCache.TryGetValue(cacheKey, out ProgramModel? cacheProgram)) { }
                {
                    logger.LogInformation("get program {id} from cache", programId);
                    if (cacheProgram is not null)
                        return cacheProgram;
                }
                var program = await context.Programms
                .FirstOrDefaultAsync(p => p.Id == programId)
                ?? throw new Exception("program not found");
                memoryCache.Set(cacheKey, program);
                return program;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to get program {id} from memory", programId);
                throw;
            }
        }


        public async Task<IEnumerable<ProgramModelDto>?> GetHeadPrograms(int headId)
        {
            try
            {
                var doctor = await context.Doctors
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == headId && d.IsHeadOfDepartment)
                ?? throw new Exception("doctor is not head of department");
                string cacheKey = $"{HEAD_PROGRAMS_CACHE_KEY_PREFIX}{doctor.DepartmentId}";
                if (memoryCache.TryGetValue(cacheKey, out IEnumerable<ProgramModelDto>? cached))
                {
                    if (cached is not null)
                    {
                        logger.LogInformation("try get head programs from cache");
                        return cached;
                    }
                }
                var programs = await context.Programms
                .Where(p => p.DepartmentId == doctor.DepartmentId)
                .Select(p => new ProgramModelDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    DegreeType = p.DegreeType,
                    DepartmentId = p.DepartmentId
                }).ToListAsync();
                memoryCache.Set(cacheKey, programs);
                return programs;
            }
            catch (System.Exception)
            {
                logger.LogWarning("head with id {headId} cann't get programs", headId);
                throw;
            }
        }

        public async Task<IEnumerable<ScheduleDto>?> GetProgramSchedulesAsync(int programId, int headId)
        {
            try
            {
                if (!await context.Doctors.AnyAsync(d => d.Id == headId))
                    throw new Exception("not allowed");

                var program = await context.Programms
                .FirstOrDefaultAsync(p => p.Id == programId)
                ?? throw new Exception("program not found");

                var courses = await context.Courses
                .Where(c => c.ProgramId == programId)
                .Select(c => new
                {
                    CourseId = c.Id,
                }).ToListAsync();
                List<ScheduleDto> schedules = [];
                for (int i = 0; i < courses.Count; i++)
                {
                    var schedulesList = await context.Schedules
                    .Where(s => s.CourseId == courses[i].CourseId)
                    .Select(s => new ScheduleDto
                    {
                        CourseId = courses[i].CourseId,
                        CourseName = s.CourseName,
                        CourseCode = s.CourseCode,
                        Building = s.Building,
                        DayOfWeek = s.DayOfWeek,
                        StartTime = s.StartTime,
                        EndTime = s.EndTime,
                        RoomNumber = s.RoomNumber,
                        ScheduleType = s.ScheduleType
                    }).ToListAsync();
                        for (int j = 0; j < schedulesList.Count; j++)
                        {
                            schedules.Add(schedulesList[j]);
                        }
                }
                return schedules;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

    }
}