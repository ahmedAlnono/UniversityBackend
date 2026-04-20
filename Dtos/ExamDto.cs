using University.Models;

namespace University.DTOs
{
    public class ExamDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public string? CourseCode { get; set; }
        public int? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int DurationInMinutes { get; set; }
        public string? Location { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public string? ExamType { get; set; }
        public string? Status { get; set; }
        public int EnrolledStudents { get; set; }
        public int SubmittedCount { get; set; }
    }

    public class CreateExamDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public int CourseId { get; set; }
        public int DoctorId { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; } = TimeSpan.FromHours(4.5);
        public TimeSpan EndTime { get; set; } = TimeSpan.FromHours(5);
        public required string Location { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public required string ExamType { get; set; }
    }

    public class UpdateExamDto
    {
        public int ExamId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public required string Location { get; set; }
        public required string Status { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public required string ExamType { get; set; }
    }

    public class ExamDetailDto : ExamDto
    {
        public List<ExamQuestionDto>? Questions { get; set; }
        public List<ExamResultDto>? Results { get; set; }
    }

    public class ExamQuestionDto : BaseDto
    {
        public int ExamId { get; set; }
        public string? QuestionText { get; set; }
        public string? QuestionType { get; set; }
        public int Marks { get; set; }
        public List<string>? Options { get; set; }
    }

    public class CreateExamQuestionDto
    {
        public required string QuestionText { get; set; }
        public required string QuestionType { get; set; }
        public int Marks { get; set; }
        public required string CorrectAnswer { get; set; }
        public required List<string> Options { get; set; }
        public int ExamId { get; set; }
    }

    public class ExamResultDto : BaseDto
    {
        public int ExamId { get; set; }
        public string? ExamTitle { get; set; }
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public int MarksObtained { get; set; }
        public double Percentage { get; set; }
        public string? Grade { get; set; }
        public string? Remarks { get; set; }
        public bool IsPassed { get; set; }
        public DateTime GradedDate { get; set; }
    }

    public class SubmitExamResultDto
    {
        public int ExamId { get; set; }
        public int StudentId { get; set; }
        public int MarksObtained { get; set; }
        public string? Remarks { get; set; }
    }

    public class ExamSubmissionDto
    {
        public int ExamId { get; set; }
        public int? StudentId { get; set; }
        public IEnumerable<AnswerSubmitionDto>? Answers { get; set; } // QuestionId -> Answer
        public IEnumerable<EssayAnswerSubmitionDto>? EssayAnswers { get; set; }
    }
    public class AnswerSubmitionDto
    {
        public int QuestionId { get; set; }
        public int SelectedOptionIndex { get; set; }
    }
    public class EssayAnswerSubmitionDto
    {
        public int QuestionId { get; set; }
        public string? Answer { get; set; }
    }

    public class ExamQuestionResponseDto
    {
        public int Id { get; set; }
        public string? QuestionText { get; set; }
        public string? QuestionType { get; set; }
        public int Marks { get; set; }
        public string? CorrectAnswer { get; set; }
        public List<string>? Options { get; set; } // Return as List<string>
        public int ExamId { get; set; }
    }
    public class UpdateExamQuestionDto
    {
        public int QuestionId { get; set; }
        public required string QuestionText { get; set; }
        public required string QuestionType { get; set; }
        public int Marks { get; set; }
        public required string CorrectAnswer { get; set; }
        public required List<string> Options { get; set; } // Optional, only if updating options
    }
    public class ExamResponseDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? Location { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public string? ExamType { get; set; }
        // public bool IsPublished { get; set; }
        public string? Status { get; set; }
        public List<ExamQuestionResponseDto>? Questions { get; set; }
    }

    public class ExamListResponseDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? CourseName { get; set; }
        public DateTime ExamDate { get; set; }
        public string? ExamType { get; set; }
        public int TotalMarks { get; set; }
        public int QuestionCount { get; set; }
        // public bool IsPublished { get; set; }
        public string? Status { get; set; }
        public IEnumerable<ExamQuestion>? Questions { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
    }

    public class BulkImportQuestionsDto
    {
        public int ExamId { get; set; }
        public required List<CreateExamQuestionDto> Questions { get; set; }
    }

    public class StudentExamDetailsDto
    {
        public int ExamId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public string? ExamType { get; set; }
        public string? Status { get; set; }
        public List<StudentExamQuestionDto> Questions { get; set; } = [];
    }

    public class StudentExamQuestionDto
    {
        public int QuestionId { get; set; }
        public string? QuestionText { get; set; }
        public string? QuestionType { get; set; }
        public int Marks { get; set; }
        public List<string> Options { get; set; } = [];
    }

    public class SubmitExamQuestionAnswerDto
    {
        public int QuestionId { get; set; }
        public int SelectedOptionIndex { get; set; }
    }
}
