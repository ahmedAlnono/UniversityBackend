using University.DTOs;
using University.Models;

namespace University.Services.Interfaces
{
    public interface IFacultyService
    {
        public Task<int?> CreateFacultyAsync(CreateFacultyDto dto);
        public Task<IEnumerable<Faculty>?> GetFacultiesAsync(int adminId);
        public Task<bool> UpdateDeanAsync(int adminId, UpdateDeanDto dto);
        public Task<bool> UpdateFacultyAsync(UpdateFacultyDto dto, int adminId);
        public Task<GeneralStatistic> GetGeneralStatisticsAsync(int adminId);
    }
}