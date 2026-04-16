using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using University.Data;
using University.DTOs;
using University.Models;
using University.Interfaces;

namespace University.Services
{
    public class ExamService(
        AppDbContext context,
        ILogger<ExamService> logger
    ) : IExamService
    {
        public async Task<int?> CreateExamAsync(CreateExamDto dto)
        {
            try
            {
                var course = await context.Courses.AnyAsync(
                    c => c.Id == dto.CourseId &&
                    c.DoctorId == dto.DoctorId
                );
                if (course is false)
                {
                    throw new Exception("course not found or doctor not allowed to create exam");
                }
                var exam = new Exam
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    CourseId = dto.CourseId,
                    DoctorId = dto.DoctorId,
                    ExamDate = dto.ExamDate,
                    StartTime = dto.StartTime,
                    EndTime = dto.EndTime,
                    Location = dto.Location,
                    TotalMarks = dto.TotalMarks,
                    PassingMarks = dto.PassingMarks,
                    ExamType = dto.ExamType,
                };
                context.Exams.Add(exam);
                await context.SaveChangesAsync();
                return exam.Id;
            }
            catch (System.Exception)
            {
                logger.LogWarning("fail to create new exam");
                throw;
            }
        }

        public async Task<bool> UpdateExamAsync(UpdateExamDto dto, int doctorId)
        {
            try
            {
                var exam = await context.Exams
                    .FirstOrDefaultAsync(e => e.Id == dto.ExamId && e.DoctorId == doctorId)
                    ?? throw new Exception("Exam not found");

                // Check if exam is published
                if (exam.Status == "Ongoing")
                {
                    throw new Exception("Cannot update published exam");
                }

                exam.Title = dto.Title;
                exam.Description = dto.Description;
                exam.ExamDate = dto.ExamDate;
                exam.StartTime = dto.StartTime;
                exam.EndTime = dto.EndTime;
                exam.Location = dto.Location;
                exam.TotalMarks = dto.TotalMarks;
                exam.PassingMarks = dto.PassingMarks;
                exam.ExamType = dto.ExamType;

                await context.SaveChangesAsync();

                logger.LogInformation("Exam {ExamId} updated successfully", exam.Id);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update exam {ExamId}", dto.ExamId);
                throw;
            }
        }

        public async Task<int?> CreateQustionAsync(CreateExamQuestionDto dto, int doctorId)
        {
            try
            {

                if (!await context.Exams.AnyAsync(
                    e => e.Id == dto.ExamId &&
                    e.DoctorId == doctorId
                ))
                {
                    throw new Exception("Exam not found or doctor can't add question to this exam");
                }
                if (dto.QuestionType == "MultipleChoice" && (dto.Options == null || dto.Options.Count < 2))
                {
                    throw new Exception("Multiple choice questions must have at least 2 options");
                }

                if (dto.QuestionType == "TrueFalse" && (dto.Options == null || dto.Options.Count != 2))
                {
                    throw new Exception("True/False questions must have exactly 2 options");
                }
                if (dto.QuestionType == "MultipleChoice" && !dto.Options.Contains(dto.CorrectAnswer))
                {
                    throw new Exception("Correct answer must be one of the options");
                }
                if (dto.QuestionType == "TrueFalse" &&
    !(dto.CorrectAnswer.Equals("True", StringComparison.OrdinalIgnoreCase) ||
      dto.CorrectAnswer.Equals("False", StringComparison.OrdinalIgnoreCase)))
                {
                    throw new Exception("True/False questions must have 'True' or 'False' as correct answer");
                }
                var optionsJson = JsonSerializer.Serialize(dto.Options);
                var question = new ExamQuestion
                {
                    QuestionText = dto.QuestionText,
                    QuestionType = dto.QuestionType,
                    Marks = dto.Marks,
                    CorrectAnswer = dto.CorrectAnswer,
                    Options = optionsJson,
                    ExamId = dto.ExamId,
                };
                context.ExamQuestions.Add(question);
                await context.SaveChangesAsync();
                logger.LogInformation("Question created successfully with ID {QuestionId} for Exam {ExamId}", question.Id, dto.ExamId);
                return question.Id;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<ExamQuestionResponseDto?> GetQuestionByIdAsync(int questionId)
        {
            try
            {
                var question = await context.ExamQuestions
                    .FirstOrDefaultAsync(q => q.Id == questionId);

                if (question == null)
                    return null;

                return new ExamQuestionResponseDto
                {
                    Id = question.Id,
                    QuestionText = question.QuestionText,
                    QuestionType = question.QuestionType,
                    Marks = question.Marks,
                    CorrectAnswer = question.CorrectAnswer,
                    Options = question.GetOptions(), // Using helper method to get parsed options
                    ExamId = question.ExamId
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get question {QuestionId}", questionId);
                throw;
            }
        }
        public async Task<bool> UpdateQuestionAsync(UpdateExamQuestionDto dto, int doctorId)
        {
            try
            {
                var question = await context.ExamQuestions
                    .Include(q => q.Exam)
                    .FirstOrDefaultAsync(q => q.Id == dto.QuestionId)
                    ?? throw new Exception("Question not found");
                if (question.Exam is null)
                {
                    throw new Exception("Exam not found");
                }
                // Verify doctor owns the exam
                if (question.Exam.DoctorId != doctorId)
                    throw new Exception("You are not authorized to update this question");

                // Update properties
                question.QuestionText = dto.QuestionText;
                question.QuestionType = dto.QuestionType;
                question.Marks = dto.Marks;
                question.CorrectAnswer = dto.CorrectAnswer;

                // Update options if provided
                if (dto.Options != null && dto.Options.Any())
                {
                    question.SetOptions(dto.Options); // Using helper method to set options
                }

                await context.SaveChangesAsync();

                logger.LogInformation("Question {QuestionId} updated successfully", question.Id);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update question {QuestionId}", dto.QuestionId);
                throw;
            }
        }

        public async Task<ExamResponseDto?> GetExamByIdAsync(int examId, int doctorId)
        {
            try
            {
                var exam = await context.Exams
                    .Include(e => e.Course)
                    .Include(e => e.ExamQuestions)
                    .FirstOrDefaultAsync(e => e.Id == examId && e.DoctorId == doctorId);

                if (exam == null)
                    return null;

                return new ExamResponseDto
                {
                    Id = exam.Id,
                    Title = exam.Title,
                    Description = exam.Description,
                    CourseId = exam.CourseId,
                    // CourseName = exam.Course.Title,
                    CourseName = exam.Course != null ? exam.Course.Title : "no couse",
                    ExamDate = exam.ExamDate,
                    StartTime = exam.StartTime,
                    EndTime = exam.EndTime,
                    Location = exam.Location,
                    TotalMarks = exam.TotalMarks,
                    PassingMarks = exam.PassingMarks,
                    ExamType = exam.ExamType,
                    Status = exam.Status,
                    Questions = exam.ExamQuestions?.Select(q => new ExamQuestionResponseDto
                    {
                        Id = q.Id,
                        QuestionText = q.QuestionText,
                        QuestionType = q.QuestionType,
                        Marks = q.Marks,
                        CorrectAnswer = q.CorrectAnswer,
                        Options = q.GetOptions(),
                        ExamId = q.ExamId
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get exam {ExamId}", examId);
                throw;
            }
        }

        public async Task<IEnumerable<ExamListResponseDto>> GetExamsByDoctorIdAsync(int doctorId)
        {
            try
            {
                var exams = await context.Exams
                    .Include(e => e.Course)
                    .Include(e => e.ExamQuestions)
                    .Where(e => e.DoctorId == doctorId && e.Course != null)
                    .OrderByDescending(e => e.ExamDate)
                    .Select(e => new ExamListResponseDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        CourseName = e.Course != null ? e.Course.Title : "No Course",
                        ExamDate = e.ExamDate,
                        ExamType = e.ExamType,
                        TotalMarks = e.TotalMarks,
                        QuestionCount = e.ExamQuestions != null ? e.ExamQuestions.Count : 0,
                        Questions = e.ExamQuestions,
                        Status = e.Status,
                        StartTime = e.StartTime,
                        EndTime = e.EndTime
                    })
                    .ToListAsync();

                return exams;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get exams for doctor {DoctorId}", doctorId);
                throw;
            }
        }

        public async Task<IEnumerable<ExamListResponseDto>> GetExamsByCourseIdAsync(int courseId)
        {
            try
            {
                var exams = await context.Exams
                    .Include(e => e.ExamQuestions)
                    .Where(e => e.CourseId == courseId)
                    .OrderByDescending(e => e.ExamDate)
                    .Select(e => new ExamListResponseDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        CourseName = e.Course != null ? e.Course.Title : "no course",
                        ExamDate = e.ExamDate,
                        ExamType = e.ExamType,
                        TotalMarks = e.TotalMarks,
                        QuestionCount = e.ExamQuestions != null ? e.ExamQuestions.Count : 0,
                        Questions = e.ExamQuestions,
                        Status = e.Status
                    })
                    .ToListAsync();

                return exams;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get exams for course {CourseId}", courseId);
                throw;
            }
        }

        public async Task<bool> PublishExamAsync(int examId, int doctorId)
        {
            try
            {
                var exam = await context.Exams
                    .Include(e => e.ExamQuestions)
                    .FirstOrDefaultAsync(e => e.Id == examId && e.DoctorId == doctorId)
                    ?? throw new Exception("Exam not found");
                if (exam.ExamQuestions is null)
                {
                    throw new Exception("question is null");
                }
                // Validate exam has questions
                if (exam.ExamQuestions.Count == 0)
                {
                    throw new Exception("Cannot publish exam without questions");
                }

                // Validate total marks match
                var totalQuestionMarks = exam.ExamQuestions.Sum(q => q.Marks);
                if (totalQuestionMarks != exam.TotalMarks)
                {
                    throw new Exception($"Total marks ({totalQuestionMarks}) does not match exam total marks ({exam.TotalMarks})");
                }

                exam.Status = "Ongoing";
                exam.ExamDate = DateTime.UtcNow;

                await context.SaveChangesAsync();

                logger.LogInformation("Exam {ExamId} published successfully", examId);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to publish exam {ExamId}", examId);
                throw;
            }
        }

        public async Task<bool> UnpublishExamAsync(int examId, int doctorId)
        {
            try
            {
                var exam = await context.Exams
                    .FirstOrDefaultAsync(e => e.Id == examId && e.DoctorId == doctorId)
                    ?? throw new Exception("Exam not found");

                exam.Status = "Cancelled";
                await context.SaveChangesAsync();

                logger.LogInformation("Exam {ExamId} unpublished successfully", examId);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to unpublish exam {ExamId}", examId);
                throw;
            }
        }

        public async Task<bool> DeleteExamAsync(int examId, int doctorId)
        {
            try
            {
                var exam = await context.Exams
                    .Include(e => e.ExamResults)
                    .FirstOrDefaultAsync(e => e.Id == examId && e.DoctorId == doctorId)
                    ?? throw new Exception("Exam not found");

                // Check if any student has submitted this exam
                if (exam.ExamResults != null && exam.ExamResults.Count != 0)
                {
                    throw new Exception("Cannot delete exam that has student submissions");
                }

                context.Exams.Remove(exam);
                await context.SaveChangesAsync();

                logger.LogInformation("Exam {ExamId} deleted successfully", examId);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to delete exam {ExamId}", examId);
                throw;
            }
        }

        public async Task<bool> DeleteQuestionAsync(int questionId, int doctorId)
        {
            try
            {
                var question = await context.ExamQuestions
                    .Include(q => q.Exam)
                    .FirstOrDefaultAsync(q => q.Id == questionId)
                    ?? throw new Exception("Question not found");
                if (question.Exam is null)
                {
                    throw new Exception("Exam is null");
                }
                // Verify doctor owns the exam
                if (question.Exam.DoctorId != doctorId)
                    throw new Exception("You are not authorized to delete this question");

                // Check if exam is already published
                if (question.Exam.Status == "Ongoing")
                {
                    throw new Exception("Cannot delete question from published exam");
                }

                context.ExamQuestions.Remove(question);
                await context.SaveChangesAsync();

                logger.LogInformation("Question {QuestionId} deleted successfully", questionId);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to delete question {QuestionId}", questionId);
                throw;
            }
        }

        public async Task<bool> ValidateExamTimingAsync(int examId)
        {
            try
            {
                var exam = await context.Exams.FindAsync(examId);
                if (exam == null)
                    return false;

                var now = DateTime.UtcNow;

                // Check if exam is active
                if (exam.ExamDate.Date != now.Date)
                    return false;

                // Check if current time is within exam duration
                if (now.TimeOfDay < exam.StartTime || now.TimeOfDay > exam.EndTime)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to validate exam timing for {ExamId}", examId);
                throw;
            }
        }

        public async Task<IEnumerable<ExamListResponseDto>> GetDoctorUpcomingExamsAsync(int doctorId)
        {
            try
            {
                var exams = await context.Exams
                    .Include(e => e.Course)
                    .Where(e => e.DoctorId == doctorId &&
                                e.ExamDate >= DateTime.UtcNow.Date &&
                                e.Status == "Scheduled")
                    .OrderBy(e => e.ExamDate)
                    .ThenBy(e => e.StartTime)
                    .Select(e => new ExamListResponseDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        CourseName = e.Course != null ? e.Course.Title : "no course",
                        ExamDate = e.ExamDate,
                        ExamType = e.ExamType,
                        TotalMarks = e.TotalMarks,
                        QuestionCount = e.ExamQuestions != null ? e.ExamQuestions.Count : 0,
                        Status = e.Status
                    })
                    .ToListAsync();

                return exams;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get upcoming exams for doctor {DoctorId}", doctorId);
                throw;
            }
        }
        public async Task<IEnumerable<ExamListResponseDto>> GetStudentUpcomingExamsAsync(int studentId)
        {
            try
            {
                var student = await context.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s =>
                s.Id == studentId)
                ?? throw new Exception("student not found");
                if (student.Enrollments is null)
                {
                    throw new Exception("No enrollments");
                }
                var enrollments = student.Enrollments;
                List<ExamListResponseDto> exams = [];
                for (int i = 0; i < enrollments.Count; i++)
                {
                    exams = await context.Exams
                        .Include(e => e.Course)
                        .Where(e => e.ExamDate >= DateTime.UtcNow.Date &&
                                    e.Status == "Scheduled")
                        .OrderBy(e => e.ExamDate)
                        .ThenBy(e => e.StartTime)
                        .Select(e => new ExamListResponseDto
                        {
                            Id = e.Id,
                            Title = e.Title,
                            CourseName = e.Course != null ? e.Course.Title : "no course",
                            ExamDate = e.ExamDate,
                            ExamType = e.ExamType,
                            TotalMarks = e.TotalMarks,
                            QuestionCount = e.ExamQuestions != null ? e.ExamQuestions.Count : 0,
                            Status = e.Status
                        })
                        .ToListAsync();
                }
                return exams;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get upcoming exams for doctor {studentId}", studentId);
                throw;
            }
        }

        public async Task<StudentExamDetailsDto?> GetExamDetailsForStudentAsync(int examId, int studentId)
        {
            try
            {
                var exam = await context.Exams
                    .Include(e => e.Course)
                    .Include(e => e.ExamQuestions)
                    .FirstOrDefaultAsync(e => e.Id == examId);

                if (exam == null)
                {
                    return null;
                }

                await ValidateStudentExamAccessAsync(exam, studentId);

                if (await context.ExamResults.AnyAsync(e => e.ExamId == exam.Id && e.StudentId == studentId))
                {
                    throw new Exception("you enterd exam already");
                }
                return new StudentExamDetailsDto
                {
                    ExamId = exam.Id,
                    Title = exam.Title,
                    Description = exam.Description,
                    CourseId = exam.CourseId,
                    CourseName = exam.Course?.Title,
                    ExamDate = exam.ExamDate,
                    StartTime = exam.StartTime,
                    EndTime = exam.EndTime,
                    TotalMarks = exam.TotalMarks,
                    PassingMarks = exam.PassingMarks,
                    ExamType = exam.ExamType,
                    Status = exam.Status,
                    Questions = exam.ExamQuestions?
                        .Select(q => new StudentExamQuestionDto
                        {
                            QuestionId = q.Id,
                            QuestionText = q.QuestionText,
                            QuestionType = q.QuestionType,
                            Marks = q.Marks,
                            Options = q.GetOptions()
                        }).ToList() ?? []
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get exam details for student {StudentId} and exam {ExamId}", studentId, examId);
                throw;
            }
        }

        public async Task<bool> AnswerQuestionAsync(int examId, int studentId, SubmitExamQuestionAnswerDto dto)
        {
            try
            {
                var exam = await context.Exams
                    .Include(e => e.ExamQuestions)
                    .FirstOrDefaultAsync(e => e.Id == examId)
                    ?? throw new Exception("Exam not found");

                await ValidateStudentExamAccessAsync(exam, studentId);

                var question = exam.ExamQuestions?.FirstOrDefault(q => q.Id == dto.QuestionId)
                    ?? throw new Exception("Question not found in this exam");

                var options = question.GetOptions();
                if (dto.SelectedOptionIndex < 0 || dto.SelectedOptionIndex >= options.Count)
                {
                    throw new Exception("Invalid selected option index");
                }

                var selectedAnswer = options[dto.SelectedOptionIndex];
                var isCorrect = string.Equals(
                    selectedAnswer.Trim(),
                    question.CorrectAnswer.Trim(),
                    StringComparison.OrdinalIgnoreCase
                );

                var enrollmentId = await GetStudentEnrollmentIdForCourseAsync(studentId, exam.CourseId);

                var examResult = await context.ExamResults
                    .FirstOrDefaultAsync(r => r.ExamId == examId && r.StudentId == studentId);

                if (examResult == null)
                {
                    examResult = new ExamResult
                    {
                        ExamId = examId,
                        StudentId = studentId,
                        MarksObtained = 0,
                        Percentage = 0,
                        IsPassed = false,
                        GradedDate = DateTime.UtcNow,
                        EnrollmentId = enrollmentId
                    };

                    context.ExamResults.Add(examResult);
                    await context.SaveChangesAsync();
                }

                var existingAnswer = await context.Set<ExamAnswer>()
                    .FirstOrDefaultAsync(a => a.ExamResultId == examResult.Id && a.ExamQuestionId == dto.QuestionId);

                var previousMarks = existingAnswer != null && existingAnswer.IsCorrect ? question.Marks : 0;
                var newMarks = isCorrect ? question.Marks : 0;

                if (existingAnswer == null)
                {
                    context.Set<ExamAnswer>().Add(new ExamAnswer
                    {
                        ExamQuestionId = dto.QuestionId,
                        ExamResultId = examResult.Id,
                        Answer = dto.SelectedOptionIndex,
                        IsCorrect = isCorrect
                    });
                }
                else
                {
                    existingAnswer.Answer = dto.SelectedOptionIndex;
                    existingAnswer.IsCorrect = isCorrect;
                }

                examResult.MarksObtained += newMarks - previousMarks;
                if (examResult.MarksObtained < 0)
                {
                    examResult.MarksObtained = 0;
                }

                examResult.Percentage = exam.TotalMarks == 0
                    ? 0
                    : (double)examResult.MarksObtained / exam.TotalMarks * 100;
                examResult.IsPassed = examResult.MarksObtained >= exam.PassingMarks;
                // examResult.Grade = examResult.IsPassed ? 0 : ;

                var answeredQuestionsCount = await context.Set<ExamAnswer>()
                    .CountAsync(a => a.ExamResultId == examResult.Id);
                examResult.Remarks = answeredQuestionsCount >= (exam.ExamQuestions?.Count ?? 0)
                    ? "Completed"
                    : "In Progress";
                examResult.GradedDate = DateTime.UtcNow;

                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to answer question {QuestionId} for student {StudentId} and exam {ExamId}", dto.QuestionId, studentId, examId);
                throw;
            }
        }
        
        // public async Task<bool> SubmitExamAsnwersAsync(int examId, int studentId, ExamSubmissionDto dtos)
        // {
        //     try
        //     {
        //         var exam = await context.Exams
        //             .Include(e => e.ExamQuestions)
        //             .FirstOrDefaultAsync(e => e.Id == examId)
        //             ?? throw new Exception("Exam not found");

        //         await ValidateStudentExamAccessAsync(exam, studentId);

        //         if (dtos.Answers != null && dtos.Answers.Any())
        //         {
        //             var examResult = await context.ExamResults
        //                 .FirstOrDefaultAsync(r => r.ExamId == examId && r.StudentId == studentId);

        //             var enrollmentId = await GetStudentEnrollmentIdForCourseAsync(studentId, exam.CourseId);

        //             if (examResult == null)
        //             {
        //                 examResult = new ExamResult
        //                 {
        //                     ExamId = examId,
        //                     StudentId = studentId,
        //                     MarksObtained = 0,
        //                     Percentage = 0,
        //                     IsPassed = false,
        //                     GradedDate = DateTime.UtcNow,
        //                     EnrollmentId = enrollmentId
        //                 };
        //                 context.ExamResults.Add(examResult);
        //                 await context.SaveChangesAsync();
        //             }
        //             foreach (var dto in dtos.Answers)
        //             {
        //                 var question = exam.ExamQuestions?.FirstOrDefault(q => q.Id == dto.QuestionId)
        //                     ?? throw new Exception($"Question not found in this exam: {dto.QuestionId}");

        //                 var options = question.GetOptions();

        //                 if (dto.SelectedOptionIndex < 0 || dto.SelectedOptionIndex >= options.Count)
        //                 {
        //                     throw new Exception($"Invalid selected option index for question {dto.QuestionId}");
        //                 }

        //                 var selectedAnswer = options[dto.SelectedOptionIndex];
        //                 var isCorrect = string.Equals(
        //                     selectedAnswer.Trim(),
        //                     question.CorrectAnswer.Trim(),
        //                     StringComparison.OrdinalIgnoreCase
        //                 );

        //                 var existingAnswer = await context.Set<ExamAnswer>()
        //                     .FirstOrDefaultAsync(a => a.ExamResultId == examResult.Id && a.ExamQuestionId == dto.QuestionId);

        //                 var previousMarks = existingAnswer != null && existingAnswer.IsCorrect ? question.Marks : 0;
        //                 var newMarks = isCorrect ? question.Marks : 0;

        //                 if (existingAnswer == null)
        //                 {
        //                     context.Set<ExamAnswer>().Add(new ExamAnswer
        //                     {
        //                         ExamQuestionId = dto.QuestionId,
        //                         ExamResultId = examResult.Id,
        //                         Answer = dto.SelectedOptionIndex,
        //                         IsCorrect = isCorrect
        //                     });
        //                 }
        //                 else
        //                 {
        //                     existingAnswer.Answer = dto.SelectedOptionIndex;
        //                     existingAnswer.IsCorrect = isCorrect;
        //                 }

        //                 examResult.MarksObtained += newMarks - previousMarks;
        //                 if (examResult.MarksObtained < 0)
        //                 {
        //                     examResult.MarksObtained = 0;
        //                 }

        //                 examResult.Percentage = exam.TotalMarks == 0
        //                     ? 0
        //                     : (double)examResult.MarksObtained / exam.TotalMarks * 100;
        //                 examResult.IsPassed = examResult.MarksObtained >= exam.PassingMarks;

        //                 var answeredQuestionsCount = await context.Set<ExamAnswer>()
        //                     .CountAsync(a => a.ExamResultId == examResult.Id);
        //                 examResult.Remarks = answeredQuestionsCount >= (exam.ExamQuestions?.Count ?? 0)
        //                     ? "Completed"
        //                     : "In Progress";
        //                 examResult.GradedDate = DateTime.UtcNow;
        //             }
        //             await context.SaveChangesAsync();
        //         }

        //         return true;
        //     }
        //     catch (Exception ex)
        //     {
        //         logger.LogError(ex, "Failed to answer all questions for student {StudentId} and exam {ExamId}", studentId, examId);
        //         throw;
        //     }
        // }
        public async Task<bool> SubmitExamAnswersAsync(int examId, int studentId, ExamSubmissionDto dtos)
        {
            try
            {
                // Load all required data in parallel
                var examTask = context.Exams
                    .Include(e => e.ExamQuestions)
                    .FirstOrDefaultAsync(e => e.Id == examId);

                var existingResultTask = context.ExamResults
                    .FirstOrDefaultAsync(r => r.ExamId == examId && r.StudentId == studentId);

                await Task.WhenAll(examTask, existingResultTask);

                var exam = examTask.Result ?? throw new Exception($"Exam {examId} not found");
                await ValidateStudentExamAccessAsync(exam, studentId);

                if (dtos.Answers == null || !dtos.Answers.Any())
                    return true;

                // Get or create exam result
                var examResult = existingResultTask.Result;
                if (examResult == null)
                {
                    var enrollmentId = await GetStudentEnrollmentIdForCourseAsync(studentId, exam.CourseId);
                    examResult = CreateExamResult(examId, studentId, enrollmentId);
                    context.ExamResults.Add(examResult);
                    await context.SaveChangesAsync();
                }

                // Load existing answers in one query
                var questionIds = dtos.Answers.Select(a => a.QuestionId).ToList();
                var existingAnswers = await context.Set<ExamAnswer>()
                    .Where(a => a.ExamResultId == examResult.Id && questionIds.Contains(a.ExamQuestionId))
                    .ToDictionaryAsync(a => a.ExamQuestionId);

                // Create question lookup
                var questionLookup = exam.ExamQuestions?.ToDictionary(q => q.Id)
                    ?? new Dictionary<int, ExamQuestion>();

                // Process all answers in memory
                var answersToAdd = new List<ExamAnswer>();
                var totalMarksObtained = examResult.MarksObtained;

                foreach (var answer in dtos.Answers)
                {
                    if (!questionLookup.TryGetValue(answer.QuestionId, out var question))
                        throw new Exception($"Question {answer.QuestionId} not found");

                    var options = question.GetOptions();
                    if (answer.SelectedOptionIndex < 0 || answer.SelectedOptionIndex >= options.Count)
                        throw new Exception($"Invalid answer for question {answer.QuestionId}");

                    var isCorrect = options[answer.SelectedOptionIndex].Trim()
                        .Equals(question.CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase);

                    if (existingAnswers.TryGetValue(answer.QuestionId, out var existingAnswer))
                    {
                        // Update existing answer
                        var previousMarks = existingAnswer.IsCorrect ? question.Marks : 0;
                        var newMarks = isCorrect ? question.Marks : 0;
                        totalMarksObtained += newMarks - previousMarks;

                        existingAnswer.Answer = answer.SelectedOptionIndex;
                        existingAnswer.IsCorrect = isCorrect;
                    }
                    else
                    {
                        // Add new answer
                        var newAnswer = new ExamAnswer
                        {
                            ExamQuestionId = question.Id,
                            ExamResultId = examResult.Id,
                            Answer = answer.SelectedOptionIndex,
                            IsCorrect = isCorrect
                        };
                        answersToAdd.Add(newAnswer);

                        if (isCorrect)
                            totalMarksObtained += question.Marks;
                    }
                }

                // Apply all changes
                if (answersToAdd.Any())
                    context.Set<ExamAnswer>().AddRange(answersToAdd);

                // Update exam result
                examResult.MarksObtained = Math.Max(0, totalMarksObtained);
                examResult.Percentage = exam.TotalMarks == 0
                    ? 0
                    : (double)examResult.MarksObtained / exam.TotalMarks * 100;
                examResult.IsPassed = examResult.MarksObtained >= exam.PassingMarks;
                examResult.GradedDate = DateTime.UtcNow;

                var totalAnsweredCount = existingAnswers.Count + answersToAdd.Count;
                examResult.Remarks = totalAnsweredCount >= (exam.ExamQuestions?.Count ?? 0)
                    ? "Completed"
                    : "In Progress";

                // Single database save
                await context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to submit answers for student {StudentId}, exam {ExamId}", studentId, examId);
                throw;
            }
        }

        private static ExamResult CreateExamResult(int examId, int studentId, int enrollmentId)
        {
            return new ExamResult
            {
                ExamId = examId,
                StudentId = studentId,
                EnrollmentId = enrollmentId,
                MarksObtained = 0,
                Percentage = 0,
                IsPassed = false,
                GradedDate = DateTime.UtcNow,
                Remarks = "In Progress"
            };
        }

        private async Task ValidateStudentExamAccessAsync(Exam exam, int studentId)
        {
            var isEnrolled = await context.Enrollments.AnyAsync(e =>
                e.StudentId == studentId &&
                e.CourseId == exam.CourseId &&
                e.IsActive &&
                e.Status == "Enrolled");

            if (!isEnrolled)
            {
                throw new Exception("Student is not enrolled in this course");
            }

            var now = DateTime.Now;
            if (exam.ExamDate.Date != now.Date)
            {
                throw new Exception("Exam is not available today");
            }
            if (now.TimeOfDay < exam.StartTime || now.TimeOfDay > exam.EndTime)
            {
                throw new Exception("Exam is not available at this time");
            }
        }

        private async Task<int> GetStudentEnrollmentIdForCourseAsync(int studentId, int courseId)
        {
            var enrollment = await context.Enrollments
                .Where(e => e.StudentId == studentId &&
                            e.CourseId == courseId &&
                            e.IsActive &&
                            e.Status == "Enrolled")
                .Select(e => new { e.Id })
                .FirstOrDefaultAsync()
                ?? throw new Exception("Student enrollment not found");

            return enrollment.Id;
        }

        public async Task<int> BulkImportQuestionsAsync(BulkImportQuestionsDto dto, int doctorId)
        {
            try
            {
                // Verify exam exists and doctor owns it
                var exam = await context.Exams
                    .FirstOrDefaultAsync(e => e.Id == dto.ExamId && e.DoctorId == doctorId)
                    ?? throw new Exception("Exam not found");

                if (exam.Status == "Ongoing")
                {
                    throw new Exception("Cannot add questions to published exam");
                }

                var questions = new List<ExamQuestion>();
                foreach (var questionDto in dto.Questions)
                {
                    var optionsJson = JsonSerializer.Serialize(questionDto.Options);

                    var question = new ExamQuestion
                    {
                        QuestionText = questionDto.QuestionText,
                        QuestionType = questionDto.QuestionType,
                        Marks = questionDto.Marks,
                        CorrectAnswer = questionDto.CorrectAnswer,
                        Options = optionsJson,
                        ExamId = dto.ExamId
                    };

                    questions.Add(question);
                }

                await context.ExamQuestions.AddRangeAsync(questions);
                await context.SaveChangesAsync();

                logger.LogInformation("Bulk imported {Count} questions to exam {ExamId}",
                    questions.Count, dto.ExamId);

                return questions.Count;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to bulk import questions to exam {ExamId}", dto.ExamId);
                throw;
            }
        }
    }
}