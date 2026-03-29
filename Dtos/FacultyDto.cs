using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    public class CreateFacultyDto
    {
        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [StringLength(20)]
        public required string Code { get; set; }

        public required string Description { get; set; }

        public int? DeanId { get; set; }

        public required string Location { get; set; }
    }
    public class UpdateFacultyDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [StringLength(20)]
        public required string Code { get; set; }

        public required string Description { get; set; }
        public required string Location { get; set; }
        public required string ContactEmail { get; set; }
        public required string ContactPhone { get; set; }
    }
    public class UpdateDeanDto
    {
        public int DeanId { get; set; }
        public int FacultyId { get; set; }
    }

    public class GeneralStatistic
    {
        public int FacultiesCount { get; set; }
        public int DepartmentsCount { get; set; }
        public int ProgramsCount { get; set; }
    }
}