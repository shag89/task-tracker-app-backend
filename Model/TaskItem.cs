using System.ComponentModel.DataAnnotations;

namespace MyTaskApplication.Model
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TaskTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public string Status { get; set; } = "Pending"; // either Pending or Completed
        [Required]
        public string Priority { get; set; } = "Low"; // either Low, Medium, High

        public DateTime? Created { get; set; } = DateTime.UtcNow;

    }
}
