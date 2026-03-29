using University.DTOs;

namespace University.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterStudentAsync(RegisterDto registerDto);
        Task<AuthResponseDto?> LoginStudentAsync(LoginDto loginDto);
        Task<AuthResponseDto?> LoginDoctorAsync(LoginDto loginDto);
        Task<AuthResponseDto?> RegisterDoctortAsync(RegisterDoctorDto registerDto);
        Task<AuthResponseDto?> RegisterAdminAsync(CreateAdminDto registerDto);
        Task<AuthResponseDto?> LoginAdminAsync(LoginDto login);
    }
}