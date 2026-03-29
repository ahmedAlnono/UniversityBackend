using University.Models;

namespace University.Services.Interfaces
{
    public interface IDoctorService
    {
        public Task<IEnumerable<Doctor>?> GetAllDoctorsAsync(int adminId);
    }
}