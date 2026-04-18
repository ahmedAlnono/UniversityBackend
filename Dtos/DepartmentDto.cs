using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    public class DepartmentDto : BaseDto
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? HeadOfDepartmentId { get; set; }
        public string? HeadOfDepartmentName { get; set; }
        public int? FacultyId { get; set; }
        public string? FacultyName { get; set; }
        public DateTime EstablishedDate { get; set; }
        public int StudentsCount { get; set; }
        public int DoctorsCount { get; set; }
        public int CoursesCount { get; set; }
    }

    public class CreateDepartmentDto
    {
        [Required]
        [StringLength(20)]
        public required string Name { get; set; }
        [Required]
        [StringLength(10)]
        public required string Code { get; set; }
        [Required]
        public required string Description { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int HeadOfDepartmentId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int FacultyId { get; set; }
        public DateTime EstablishedDate { get; set; }
        [Required]
        [Range(40, 100)]
        public int MinPersentage {get;set;}
    }

    public class UpdateDepartmentDto
    {
        [Required]
        public required int Id { get; set; }
        [Required]
        [StringLength(20)]
        public required string Name { get; set; }
        [Required]
        public required string Description { get; set; }
        public int MinPersentage { get; set; } = 0;
        [Required]
        public required int HeadOfDepartmentId { get; set; }
        [Required]
        public required int FacultyId { get; set; }
    }
    public class UpdateHeadOfDepartment
    {
        [Required]
        public required int DepartmentId { get; set; }
        [Required]
        public required int HeadOfDepartmentId { get; set; }
    }

    public class FacultyDto : BaseDto
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? DeanId { get; set; }
        public string? DeanName { get; set; }
        public string? Location { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public int DepartmentsCount { get; set; }
    }

    public class ProgramDto : BaseDto
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int DurationInYears { get; set; }
        public int TotalCredits { get; set; }
        public string? DegreeType { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public bool IsActive { get; set; }
    }
}