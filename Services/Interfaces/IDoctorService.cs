using University.DTOs;
using University.Models;

namespace University.Services.Interfaces
{
    public interface IDoctorService
    {
        public Task<IEnumerable<Doctor>?> GetAllDoctorsAsync(int adminId);
        public Task<DoctorDto?> GetDoctorsAsync(int doctorId);
        public Task<DoctorDashBoardStatistics?> GetDoctorDashBoardStatisticsAsync(int doctorId);
    }
}