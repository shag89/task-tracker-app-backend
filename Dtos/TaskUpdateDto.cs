using System.ComponentModel.DataAnnotations;

namespace MyTaskApplication.Dtos
{
    public class TaskUpdateDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string TaskTitle { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string Priority { get; set; } = "Low";
        public string? Status { get; set; } = "Pending";
    }
}
