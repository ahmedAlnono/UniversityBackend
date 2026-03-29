using System.ComponentModel.DataAnnotations;
using University.Models;

namespace University.DTOs
{
    public class AdminDto : BaseUserDto
    {
        public string? AdminNumber { get; set; }
        public string? Position { get; set; }
        public DateTime JoinedDate { get; set; }
        public string? Responsibilities { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
    }
    public class GetAdminDto
    {
        [Required]
        public required string AdminNumber { get; set; }
        public required string Password { get; set; }
    }

    public class CreateAdminDto
    {
        [Required]
        public required string AddNew { get; set; }

        [Required]
        public required string FirstName { get; set; }
        [Required]
        public required string LastName { get; set; }
        [Required]
        public required string Email { get; set; }
        [Required]
        public required string Password { get; set; }
        [Required]
        public required string PhoneNumber { get; set; }
        [Required]
        public required string Address { get; set; }
        // [Required]
        // public DateTime DateOfBirth { get; set; }
        [Required]
        public required string AdminNumber { get; set; }
        [Required]
        public required string Position { get; set; }
        public required string Responsibilities { get; set; }
        public int? DepartmentId { get; set; }
    }

    public class UpdateAdminDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? Position { get; set; }
        public string? Responsibilities { get; set; }
        public int? DepartmentId { get; set; }
    }
    public class DashboardDto
    {
        public IEnumerable<Doctor>? Doctors {get;set;}
        public IEnumerable<ProgramModel>? Programs {get;set;}
        public IEnumerable<Department>? Departments {get;set;}
        public IEnumerable<Faculty>? Faculties {get;set;}
    }
}