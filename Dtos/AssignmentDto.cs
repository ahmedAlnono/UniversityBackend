using System.ComponentModel.DataAnnotations;

namespace University.DTOs
{
    public class AssignmentDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public DateTime DueDate { get; set; }
        public int TotalMarks { get; set; }
        public string? AssignmentType { get; set; }
        public List<string>? FileAttachments { get; set; }
        public bool IsGroupAssignment { get; set; }
        public DateTime CreatedAt { get; set; }
        public int SubmissionsCount { get; set; }
        public int GradedCount { get; set; }
    }

    public class CreateAssignmentDto
    {
        [Required]
        public required string Title { get; set; }
        [Required]
        public required string Description { get; set; }
        [Required]
        public int CourseId { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        [Required]
        public int TotalMarks { get; set; }
        [Required]
        public required string AssignmentType { get; set; }
        public List<string>? FileAttachments { get; set; }
        public bool IsGroupAssignment { get; set; } = false;
    }

    public class UpdateAssignmentDto
    {
        public required int Id {get;set;}
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public int TotalMarks { get; set; }
        public List<string>? FileAttachments { get; set; }
    }

    public class AssignmentSubmissionDto : BaseDto
    {
        public int AssignmentId { get; set; }
        public string? AssignmentTitle { get; set; }
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string? SubmissionText { get; set; }
        public List<string>? FileAttachments { get; set; }
        public int? MarksObtained { get; set; }
        public string? Feedback { get; set; }
        public DateTime? GradedDate { get; set; }
        public string? Status { get; set; }
        public bool IsLate { get; set; }
    }

    public class CreateAssignmentSubmissionDto
    {
        public int AssignmentId { get; set; }
        public string? SubmissionText { get; set; }
        public List<string>? FileAttachments { get; set; }
    }

    public class GradeAssignmentDto
    {
        public int SubmissionId { get; set; }
        public int MarksObtained { get; set; }
        public string? Feedback { get; set; }
    }
}