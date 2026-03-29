using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.Models
{
    public class Faculty
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [StringLength(20)]
        public required string Code { get; set; }

        public required string Description { get; set; }

        public int? DeanId { get; set; }

        public required string Location { get; set; }

        public required string ContactEmail { get; set; }

        public required string ContactPhone { get; set; }

        // Navigation properties
        [ForeignKey("DeanId")]
        public virtual Doctor? Dean { get; set; }
        public virtual ICollection<Department>? Departments { get; set; }
    }
}