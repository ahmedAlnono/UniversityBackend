using Microsoft.EntityFrameworkCore;
using University.Data;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class DoctorService(
        AppDbContext context,
        ILogger<DoctorService> logger
    ):IDoctorService
    {
        public async Task<IEnumerable<Doctor>?> GetAllDoctorsAsync(int adminId)
        {
            try
            {
                if(!await context.Admins.AnyAsync(a => a.Id == adminId))
                {
                    throw new Exception("you are not admin");
                }
                return await context.Doctors.ToListAsync();
            }
            catch (System.Exception)
            {
               logger.LogWarning("un able to get all doctors"); 
                throw;
            }
        }
    }
}