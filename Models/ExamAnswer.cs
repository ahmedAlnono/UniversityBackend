using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.Models
{
    public class ExamAnswer
    {
        [Key]
        public int Id { get; set; }

        public int ExamQuestionId { get; set; }
        public int Answer { get; set; }
        public bool IsCorrect { get; set; }
        public virtual ExamQuestion? ExamQuestion { get; set; }
        public int ExamResultId { get; set; }
        [ForeignKey("ExamResultId")]
        public virtual ExamResult? ExamResult { get; set; }
    }
}