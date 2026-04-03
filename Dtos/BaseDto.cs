using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    public abstract class BaseDto
    {
        public int Id { get; set; }
    }

    public abstract class BaseUserDto : BaseDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        // public DateTime DateOfBirth { get; set; }
        public string? FullName { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool IsActive { get; set; }
    }

    public class LoginDto
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class RegisterDto
    {
        [Required]

        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        // [Required]
        // public DateTime DateOfBirth { get; set; }
    }
    public class RegisterDoctorDto : RegisterDto
    {
        public required string Specialization { get; set; }
        public required string Qualification { get; set; }
        public required int DepartmentId {get;set;}
    }

    public class AuthResponseDto
    {
        public string? Token { get; set; }
        public DateTime Expiration { get; set; }
        public string? UserType { get; set; }
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }
}