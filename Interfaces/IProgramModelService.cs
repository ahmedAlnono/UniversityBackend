using University.DTOs;
using University.Models;

namespace University.Interfaces
{
    public interface IProgramModelService
    {
        public Task<int?> CreateProgramModelAsync(CreateProgramModel dto);
        public Task<IEnumerable<ProgramModel>> GetAllProgramesAsync(int adminId);
        public Task<IEnumerable<ProgramModelDto>?> GetHeadPrograms(int headId);
        public Task<IEnumerable<ScheduleDto>?> GetProgramSchedulesAsync(int programId, int headId);

    }
}