using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace University.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [StringLength(20)]
        public required string Code { get; set; }

        public required string Description { get; set; }

        public int HeadOfDepartmentId { get; set; }

        public int? FacultyId { get; set; }

        public DateTime EstablishedDate { get; set; }=DateTime.UtcNow;
        public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
        public DateTime UpdatedAt {get;set;}
        public int MinPersentage { get; set; }

        // Navigation properties
        [JsonIgnore]
        [ForeignKey("HeadOfDepartmentId")]
        public virtual Doctor? HeadOfDepartment { get; set; }
        [JsonIgnore]
        public virtual Faculty? Faculty { get; set; }
        [JsonIgnore]
        public virtual ICollection<Student>? Students { get; set; }
        [JsonIgnore]
        public virtual ICollection<Doctor>? Doctors { get; set; }
        [JsonIgnore]
        public virtual ICollection<Course>? Courses { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProgramModel>? Programs { get; set; }
    }
}