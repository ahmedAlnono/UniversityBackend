using System.ComponentModel.DataAnnotations;
using QRCoder.Extensions;

namespace University.DTOs
{
    public class CourseMaterialDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? MaterialType { get; set; }
        public string? FileUrl { get; set; }
        public DateTime UploadedAt { get; set; }
        public int Downloads { get; set; }
    }

    public class CreateCourseMaterialDto
    {
        [Required]
        [Length(3,50)]
        public required string Title { get; set; }
        [Required]
        public required string Description { get; set; }
        [Required]
        [Range(0,int.MaxValue)]
        public required int CourseId { get; set; }
        [Required]
        public required string MaterialType { get; set; }
        [Required]
        // [Url]
        public required string FileUrl { get; set; }
        [Required]
        public required DateTime StartDate{get;set;}
    }

    public class UpdateCourseMaterialDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? FileUrl { get; set; }
    }
}