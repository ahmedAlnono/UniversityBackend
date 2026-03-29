using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Models;
using System.Security.Cryptography;
using System.Text;
using University.Services.Interfaces;

namespace University.Services
{
    public class AuthService(
        AppDbContext context,
        ITokenService tokenService,
        ILogger<AuthService> logger) : IAuthService
    {
        private readonly AppDbContext _context = context;
        private readonly ITokenService _tokenService = tokenService;
        private readonly ILogger<AuthService> _logger = logger;

        public async Task<AuthResponseDto?> RegisterStudentAsync(RegisterDto registerDto)
        {
            try
            {
                // Check if user exists
                if (await _context.Students.AnyAsync(u => u.Email == registerDto.Email))
                    throw new Exception("Email already exists");

                if (await _context.Students.AnyAsync(u => u.PhoneNumber == registerDto.PhoneNumber))
                    throw new Exception("Phone already exists");

                // Create password hash
                using var hmac = new HMACSHA512();
                var passwordSalt = hmac.Key;
                var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password));
                var student = new Student
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Email = registerDto.Email,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    CreatedAt = DateTime.UtcNow,
                    PhoneNumber = registerDto.PhoneNumber,
                    EnrollmentDate = DateTime.Now,
                    // DateOfBirth = registerDto.DateOfBirth
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                // Generate token
                var token = _tokenService.GenerateStudentToken(student);

                return new AuthResponseDto
                {
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60),
                    UserType = "Student",
                    FullName = student.FullName,
                    Email = student.Email
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                throw;
            }
        }

        public async Task<AuthResponseDto?> LoginStudentAsync(LoginDto loginDto)
        {
            try
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

                if (student == null)
                    return null;

                // Verify password
                using var hmac = new HMACSHA512(student.PasswordSalt);
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != student.PasswordHash[i])
                        return null;
                }

                // Generate token
                var token = _tokenService.GenerateStudentToken(student);

                return new AuthResponseDto
                {
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60),
                    UserType = "Student",
                    FullName = student.FullName,
                    Email = student.Email
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                throw;
            }
        }



        public async Task<AuthResponseDto?> RegisterDoctortAsync(RegisterDoctorDto registerDto)
        {
            try
            {
                // Check if user exists
                if (await _context.Doctors.AnyAsync(u => u.Email == registerDto.Email))
                    throw new Exception("Email already exists");

                if (await _context.Doctors.AnyAsync(u => u.PhoneNumber == registerDto.PhoneNumber))
                    throw new Exception("Phone already exists");

                // Create password hash
                using var hmac = new HMACSHA512();
                var passwordSalt = hmac.Key;
                var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password));
                Console.WriteLine(DateTime.Now);
                var doctor = new Doctor
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Email = registerDto.Email,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    CreatedAt = DateTime.UtcNow,
                    PhoneNumber = registerDto.PhoneNumber,
                    // DateOfBirth = registerDto.DateOfBirth,
                    Qualification = registerDto.Qualification,
                    Specialization = registerDto.Specialization
                };

                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();

                // Generate token
                var token = _tokenService.GenerateDoctorToken(doctor);

                return new AuthResponseDto
                {
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60),
                    UserType = "Doctor",
                    FullName = doctor.FullName,
                    Email = doctor.Email
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration new Doctor");
                throw;
            }
        }

        public async Task<AuthResponseDto?> LoginDoctorAsync(LoginDto loginDto)
        {
            try
            {
                var doctor = await _context.Doctors
                    .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

                if (doctor == null)
                    return null;
                // Verify password
                using var hmac = new HMACSHA512(doctor.PasswordSalt);
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != doctor.PasswordHash[i])
                        return null;
                }

                // Generate token
                var token = _tokenService.GenerateDoctorToken(doctor);

                return new AuthResponseDto
                {
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60),
                    UserType = "Doctor",
                    FullName = doctor.FullName,
                    Email = doctor.Email
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                throw;
            }
        }


        public async Task<AuthResponseDto?> RegisterAdminAsync(CreateAdminDto registerDto)
        {
            try
            {
                if (string.Compare(registerDto.AddNew, "ASG43GDF$dfg$#G43") != 0)
                {
                    _logger.LogCritical("New Admin Try To Create");
                    throw new Exception("Cann't Create new admin");
                }
                // Check if user exists
                if (await _context.Admins.AnyAsync(u => u.AdminNumber == registerDto.AdminNumber))
                    throw new Exception("Admin Allready exists");

                if (await _context.Admins.AnyAsync(u => u.Email == registerDto.Email))
                    throw new Exception("Email already exists");

                if (await _context.Admins.AnyAsync(u => u.PhoneNumber == registerDto.PhoneNumber))
                    throw new Exception("Phone already exists");
                // Create password hash
                using var hmac = new HMACSHA512();
                var passwordSalt = hmac.Key;
                var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password));
                var admin = new Admin
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Email = registerDto.Email,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    CreatedAt = DateTime.UtcNow,
                    PhoneNumber = registerDto.PhoneNumber,
                    AdminNumber = registerDto.AdminNumber,
                    Position = registerDto.Position,
                    Responsibilities = registerDto.Responsibilities,
                    IsActive = false
                };

                _context.Admins.Add(admin);
                await _context.SaveChangesAsync();

                // Generate token
                var token = _tokenService.GenerateAdminToken(admin);

                return new AuthResponseDto
                {
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60),
                    UserType = "Admin",
                    FullName = admin.FullName,
                    Email = admin.Email
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration new Doctor");
                throw;
            }
        }

        public async Task<AuthResponseDto?> LoginAdminAsync(LoginDto loginDto)
        {
            try
            {
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

                if (admin == null)
                    return null;

                // Verify password
                using var hmac = new HMACSHA512(admin.PasswordSalt);
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != admin.PasswordHash[i])
                        return null;
                }

                // Generate token
                var token = _tokenService.GenerateAdminToken(admin);

                return new AuthResponseDto
                {
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60),
                    UserType = "Admin",
                    FullName = admin.FullName,
                    Email = admin.Email
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                throw;
            }
        }


    }
}