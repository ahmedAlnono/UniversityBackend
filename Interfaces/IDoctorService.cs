using University.DTOs;
using University.Models;

namespace University.Interfaces
{
    public interface IDoctorService
    {
        public Task<IEnumerable<Doctor>?> GetAllDoctorsAsync(int adminId);
        public Task<DoctorDto?> GetDoctorsAsync(int doctorId);
        public Task<DoctorDashBoardStatistics?> GetDoctorDashBoardStatisticsAsync(int doctorId);
        public Task<bool?> CreateScheduleAsync(CreateScheduleDto dto, int headId);

    }
}