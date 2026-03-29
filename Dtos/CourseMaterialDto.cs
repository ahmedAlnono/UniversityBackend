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
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required int CourseId { get; set; }
        public required string MaterialType { get; set; }
        public required string FileUrl { get; set; }
    }

    public class UpdateCourseMaterialDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? FileUrl { get; set; }
    }
}