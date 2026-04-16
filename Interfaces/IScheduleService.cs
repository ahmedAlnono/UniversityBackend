using University.DTOs;

namespace University.Interfaces
{
    public interface IScheduleService
    {
        public Task<IEnumerable<ScheduleDto>?> GetStudentSchedulesAsync(int studentId);
        public Task<bool?> CreateScheduleAsync(CreateScheduleDto dto, int headId);
        public Task<IEnumerable<ScheduleDto>?> GetProgramSchedulesAsync(int programId, int headId);
        public Task<bool?> UpdateScheduleAsync(UpdateScheduleDto dto);
        public Task<bool?> DeleteScheduleAsync(int scheduleId, int headId);
    }
}