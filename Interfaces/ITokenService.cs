using University.Models;

namespace University.Interfaces
{
    public interface ITokenService
    {
        string GenerateStudentToken(Student user);
        string GenerateDoctorToken(Doctor user);
        string GenerateAdminToken(Admin admin);
    }
}