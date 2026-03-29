using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    public class ProgramModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [StringLength(20)]
        public required string Code { get; set; }

        public required string Description { get; set; }

        public int DurationInYears { get; set; }

        public int TotalCredits { get; set; }

        public required string DegreeType { get; set; } // Bachelor, Master, PhD

        public int? DepartmentId { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual Department? Department { get; set; }
        public virtual ICollection<Course>? Courses { get; set; }
        public virtual ICollection<Student>? Students { get; set; }
    }
}