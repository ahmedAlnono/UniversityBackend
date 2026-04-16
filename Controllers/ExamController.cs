using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using University.DTOs;
using University.Interfaces;

namespace University.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ExamController(
        IExamService examService,
        ILogger<ExamController> logger
    ) : ControllerBase
    {
        [Authorize(Roles = "Doctor")]
        [HttpPost("")]
        public async Task<IActionResult> CreateExam([FromBody] CreateExamDto dto)
        {
            try
            {
                // var claims = User.Claims.Select(c => new
                // {
                //     Type = c.Type,
                //     Value = c.Value,
                //     ValueType = c.ValueType
                // });
                // var doctorId = claims.ToList()[0].Value;
                dto.DoctorId = GetIdRole(User);
                var result = await examService.CreateExamAsync(dto);
                return Ok(new { ExamId = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to create new exam");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("")]
        public async Task<IActionResult> UpdateExam([FromBody] UpdateExamDto dto)
        {
            try
            {
                // var claims = User.Claims.Select(c => new
                // {
                //     Type = c.Type,
                //     Value = c.Value,
                //     ValueType = c.ValueType
                // });
                // var doctorId = claims.ToList()[0].Value;
                var result = await examService.UpdateExamAsync(dto, GetIdRole(User));
                return Ok(new { Success = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to update exam");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpDelete("exam/{examId}")]
        public async Task<IActionResult> DeleteExam(int examId)
        {
            try
            {
                // var claims = User.Claims.Select(c => new
                // {
                //     Type = c.Type,
                //     Value = c.Value,
                //     ValueType = c.ValueType
                // });
                // var doctorId = claims.ToList()[0].Value;
                var result = await examService.DeleteExamAsync(examId, GetIdRole(User));
                return Ok(new { Success = result, Message = "Exam deleted successfully" });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to delete exam");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("exam/{examId}")]
        public async Task<IActionResult> GetExamById(int examId)
        {
            try
            {
                // var claims = User.Claims.Select(c => new
                // {
                //     Type = c.Type,
                //     Value = c.Value,
                //     ValueType = c.ValueType
                // });
                // var doctorId = claims.ToList()[0].Value;
                var result = await examService.GetExamByIdAsync(examId, GetIdRole(User));
                if (result == null)
                {
                    return NotFound(new { Message = "Exam not found" });
                }
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get exam");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("my-exams")]
        public async Task<IActionResult> GetMyExams()
        {
            try
            {
                return Ok(await examService.GetExamsByDoctorIdAsync(GetIdRole(User)));
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get exams");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("course/{courseId}/exams")]
        public async Task<IActionResult> GetExamsByCourseId(int courseId)
        {
            try
            {
                var result = await examService.GetExamsByCourseIdAsync(courseId);
                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get exams by course");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("upcoming-exams")]
        public async Task<IActionResult> GetUpcomingExams()
        {
            try
            {
                return Ok(await examService.GetStudentUpcomingExamsAsync(GetIdRole(User)));
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get upcoming exams");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost("exam/{examId}/publish")]
        public async Task<IActionResult> PublishExam(int examId)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var doctorId = claims.ToList()[0].Value;

                var result = await examService.PublishExamAsync(examId, int.Parse(doctorId));
                return Ok(new { Success = result, Message = "Exam published successfully" });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to publish exam");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost("exam/{examId}/unpublish")]
        public async Task<IActionResult> UnpublishExam(int examId)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var doctorId = claims.ToList()[0].Value;

                var result = await examService.UnpublishExamAsync(examId, int.Parse(doctorId));
                return Ok(new { Success = result, Message = "Exam unpublished successfully" });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to unpublish exam");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost("question")]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateExamQuestionDto dto)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var doctorId = claims.ToList()[0].Value;

                var result = await examService.CreateQustionAsync(dto, int.Parse(doctorId));
                return Ok(new { QuestionId = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to create question");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("question")]
        public async Task<IActionResult> UpdateQuestion([FromBody] UpdateExamQuestionDto dto)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var doctorId = claims.ToList()[0].Value;

                var result = await examService.UpdateQuestionAsync(dto, int.Parse(doctorId));
                return Ok(new { Success = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to update question");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpDelete("question/{questionId}")]
        public async Task<IActionResult> DeleteQuestion(int questionId)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var doctorId = claims.ToList()[0].Value;

                var result = await examService.DeleteQuestionAsync(questionId, int.Parse(doctorId));
                return Ok(new { Success = result, Message = "Question deleted successfully" });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to delete question");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("question/{questionId}")]
        public async Task<IActionResult> GetQuestionById(int questionId)
        {
            try
            {
                var result = await examService.GetQuestionByIdAsync(questionId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get question");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost("questions/bulk-import")]
        public async Task<IActionResult> BulkImportQuestions([FromBody] BulkImportQuestionsDto dto)
        {
            try
            {
                var claims = User.Claims.Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType
                });
                var doctorId = claims.ToList()[0].Value;

                var result = await examService.BulkImportQuestionsAsync(dto, int.Parse(doctorId));
                return Ok(new { Success = true, Count = result, Message = $"{result} questions imported successfully" });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to bulk import questions");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("exam/{examId}/validate-timing")]
        public async Task<IActionResult> ValidateExamTiming(int examId)
        {
            try
            {
                var result = await examService.ValidateExamTimingAsync(examId);
                return Ok(new { Success = true, IsValid = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to validate exam timing");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Student")]
        [HttpGet("student/exam/{examId}")]
        public async Task<IActionResult> GetExamDetailsForStudent(int examId)
        {
            try
            {
                var result = await examService.GetExamDetailsForStudentAsync(examId, GetIdRole(User));
                if (result == null)
                {
                    return NotFound(new { Message = "Exam not found" });
                }

                return Ok(new { Success = true, Data = result });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to get student exam details");
                return BadRequest(new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Student")]
        [HttpPost("student/exam/{examId}/answer")]
        public async Task<IActionResult> AnswerQuestion(int examId, [FromBody] SubmitExamQuestionAnswerDto dto)
        {
            try
            {
                var result = await examService.AnswerQuestionAsync(examId, GetIdRole(User), dto);
                return Ok(new { Success = result, Message = "Answer submitted successfully" });
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Fail to submit answer");
                return BadRequest(new { Message = ex.Message });
            }
        }


        [Authorize(Roles = "Student")]
        [HttpPost("student/exam/{examId}/submit")]
        public async Task<ActionResult> SubmitExamAnswers(int examId, [FromBody] ExamSubmissionDto dto)
        {
            try
            {
                return Ok(await examService.SubmitExamAnswersAsync(examId,GetIdRole(User),dto));
            }
            catch (System.Exception)
            {
                throw ;
                // return BadRequest("fail to submit answers");
            }
        }
        private int GetIdRole(ClaimsPrincipal User)
        {

            return int.Parse(User.Claims.Select(c => new
            {
                Type = c.Type,
                Value = c.Value,
                ValueType = c.ValueType
            }).ToList()[0].Value);
        }
        private string GetRole(ClaimsPrincipal User)
        {
            return User.Claims.Select(c => new
            {
                Type = c.Type,
                Value = c.Value,
                ValueType = c.ValueType
            }).ToList()[4].Value;
        }
    }
}