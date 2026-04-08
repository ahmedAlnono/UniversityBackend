using University.DTOs;
using University.Models;

namespace University.Services.Interfaces
{
    public interface IProgramModelService
    {
        public Task<int?> CreateProgramModelAsync(CreateProgramModel dto);
        public Task<IEnumerable<ProgramModel>> GetAllProgramesAsync(int adminId);
        public Task<IEnumerable<ProgramModelDto>?> GetHeadPrograms(int headId);

    }
}