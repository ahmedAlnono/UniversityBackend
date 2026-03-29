using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using University.Data;

namespace University.Utility
{
    public class Validation
    {
        public async Task<bool> CheckAdmin(AppDbContext contex, int adminId)
        {
            try
            {
                if(await contex.Admins.AnyAsync(a=>a.Id == adminId))
                {
                    return true;
                }
                return false;
            }
            catch (System.Exception)
            {
                
                throw;
            }
        }
    }
}