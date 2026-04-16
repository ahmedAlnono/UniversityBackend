using University.DTOs;

namespace University.Interfaces
{
    public interface IExamService
    {

        Task<int?> CreateExamAsync(CreateExamDto dto);
        Task<bool> UpdateExamAsync(UpdateExamDto dto, int doctorId);
        Task<bool> DeleteExamAsync(int examId, int doctorId);
        Task<ExamResponseDto?> GetExamByIdAsync(int examId, int doctorId);
        Task<IEnumerable<ExamListResponseDto>> GetExamsByDoctorIdAsync(int doctorId);
        Task<IEnumerable<ExamListResponseDto>> GetExamsByCourseIdAsync(int courseId);
        Task<IEnumerable<ExamListResponseDto>> GetDoctorUpcomingExamsAsync(int doctorId);
        Task<IEnumerable<ExamListResponseDto>> GetStudentUpcomingExamsAsync(int studentId);
        Task<bool> PublishExamAsync(int examId, int doctorId);
        Task<bool> UnpublishExamAsync(int examId, int doctorId);

        Task<int?> CreateQustionAsync(CreateExamQuestionDto dto, int doctorId);
        Task<bool> UpdateQuestionAsync(UpdateExamQuestionDto dto, int doctorId);
        Task<bool> DeleteQuestionAsync(int questionId, int doctorId);
        Task<ExamQuestionResponseDto?> GetQuestionByIdAsync(int questionId);
        Task<int> BulkImportQuestionsAsync(BulkImportQuestionsDto dto, int doctorId);

        Task<bool> ValidateExamTimingAsync(int examId);
        Task<StudentExamDetailsDto?> GetExamDetailsForStudentAsync(int examId, int studentId);
        Task<bool> AnswerQuestionAsync(int examId, int studentId, SubmitExamQuestionAnswerDto dto);
        public Task<bool> SubmitExamAnswersAsync(int examId, int studentId, ExamSubmissionDto dtos);

    }
}
