using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace University.Models
{
    public class ExamQuestion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExamId { get; set; }

        public required string QuestionText { get; set; }

        public required string QuestionType { get; set; } // MultipleChoice, TrueFalse, Essay, ShortAnswer

        public int Marks { get; set; }

        public required string CorrectAnswer { get; set; }

        public required string Options { get; set; } // JSON string for multiple choice options

        // Navigation properties
        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }

        public void SetOptions(List<string> options)
        {
            Options = JsonSerializer.Serialize(options);
        }

        public List<string> GetOptions()
        {
            if (string.IsNullOrEmpty(Options))
                return [];

            try
            {
                return JsonSerializer.Deserialize<List<string>>(Options) ?? [];
            }
            catch
            {
                return [];
            }
        }
    }

}