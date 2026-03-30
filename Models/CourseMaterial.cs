using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.Models
{
    public class CourseMaterial
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Title { get; set; }

        public required string Description { get; set; }

        [Required]
        public int CourseId { get; set; }

        public int? DoctorId { get; set; }

        public required string MaterialType { get; set; } // PDF, Video, Link, Presentation

        public required string FileUrl { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public DateTime StartDate {get;set;} = DateTime.UtcNow;
        public int Downloads { get; set; } = 0;

        // Navigation properties
        public virtual Course? Course { get; set; }
        [ForeignKey("DoctorId")]
        public virtual Doctor? UploadedBy { get; set; }
    }
}