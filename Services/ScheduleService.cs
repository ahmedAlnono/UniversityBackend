using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Interfaces;
using University.Models;

namespace University.Services
{
    public class ScheduleService(
        ILogger<ScheduleService> logger,
        AppDbContext context
    ) : IScheduleService
    {
        public async Task<IEnumerable<ScheduleDto>?> GetStudentSchedulesAsync(int studentId)
        {
            var schedules = await (
                from enrollment in context.Enrollments
                where enrollment.StudentId == studentId && enrollment.IsActive
                join schedule in context.Schedules on enrollment.CourseId equals schedule.CourseId
                join course in context.Courses on enrollment.CourseId equals course.Id
                select new ScheduleDto
                {
                    CourseId = schedule.CourseId,
                    CourseName = course.Title,
                    CourseCode = course.Code,
                    Building = schedule.Building,
                    DayOfWeek = schedule.DayOfWeek,
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime,
                    RoomNumber = schedule.RoomNumber,
                    ScheduleType = schedule.ScheduleType
                })
                .ToListAsync();

            return schedules;
        }

        public async Task<bool?> CreateScheduleAsync(CreateScheduleDto dto, int headId)
        {
            try
            {
                if (!await context.Doctors
                .AnyAsync(d => d.Id == headId && d.IsHeadOfDepartment))
                    throw new Exception("you are not allowd to creat schedule");
                var course = await context.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == dto.CourseId)
                ?? throw new KeyNotFoundException("course not found");
                var schedule = new Schedule
                {
                    CourseId = dto.CourseId,
                    CourseCode = course.Code,
                    CourseName = course.Title,
                    DayOfWeek = dto.DayOfWeek,
                    StartTime = dto.StartTime,
                    EndTime = dto.EndTime,
                    RoomNumber = dto.RoomNumber,
                    Building = dto.Building,
                    ScheduleType = dto.ScheduleType ?? "Lecture,"
                };
                await context.Schedules.AddAsync(schedule);
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogError("fail to create new schedule with doctor {headId}", headId);
                return false;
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
                        Id = s.Id,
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
                logger.LogError("Fail to get program schedules for program {programId}", programId);
                throw;
            }
        }

        public async Task<bool?> UpdateScheduleAsync(UpdateScheduleDto dto)
        {
            try
            {
                var schedule = await context.Schedules
                .FirstOrDefaultAsync(s=>s.Id == dto.Id)
                ?? throw new KeyNotFoundException("Schedule not found");
                schedule.Building = dto.Building;
                schedule.RoomNumber = dto.RoomNumber;
                schedule.DayOfWeek = dto.DayOfWeek;
                schedule.StartTime = dto.StartTime;
                schedule.EndTime = dto.EndTime;
                schedule.ScheduleType = dto.ScheduleType?? "Lecture";
                await context.SaveChangesAsync();
                return true;
            }
            catch (System.Exception)
            {
                logger.LogWarning("Fail to update schedule with id {is}",dto.Id);
                return false;
            }
        }

        public async Task<bool?> DeleteScheduleAsync(int scheduleId, int headId)
        {
            try
            {
                if(!await context.Doctors.AnyAsync(d=>d.Id == headId))
                    throw new UnauthorizedAccessException("you are not head");
                var schedule = await context.Schedules
                .FirstOrDefaultAsync(s=>s.Id == scheduleId)
                ?? throw new KeyNotFoundException("scheule not found");

                context.Schedules.Remove(schedule);     
                await context.SaveChangesAsync();
                return true;       
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to delete schedule with id {id}",scheduleId);
                return false;
            }
        }
    
    }
}