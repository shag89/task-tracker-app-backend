using System.ComponentModel.DataAnnotations;

namespace MyTaskApplication.Dtos
{
    public class TaskCreateDto
    {
        [Required]
        public string TaskTitle { get; set; } = string.Empty;
        public string? Description {  get; set; }

        [Required]
        public string? Priority { get; set; }

    }
}
