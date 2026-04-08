using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    public class CreateProgramModel
    {
        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [StringLength(20)]
        public required string Code { get; set; }

        [Required]
        public required string Description { get; set; }

        [Required]
        public int DurationInYears { get; set; }

        [Required]
        public int TotalCredits { get; set; }

        [Required]
        public required string DegreeType { get; set; } // Bachelor, Master, PhD

        [Required]
        public int DepartmentId { get; set; }

        public bool IsActive { get; set; } = true;
    }
    public class UpdateProgramModel
    {
        public required int ProgramId{get;set;}
        public required int TotalCredits{get;set;}
        public required string DegreeType {get;set;}
        public required int DepartmentId {get;set;}
        public required bool IsActive {get;set;}
    }

    public class ProgramModelDto
    {
        public int Id {get;set;}
        public string? Name{get;set;}
        public int DepartmentId {get;set;}
        public string? DegreeType {get;set;}
    }
}