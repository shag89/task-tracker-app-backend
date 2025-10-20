namespace MyTaskApplication.Dtos
{
    public class TaskReadDto
    {
        public int Id { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Priority { get; set; } = "Low";
        public string Status { get; set; } = "Pending";
        public DateTime? CreatedAt { get; set; }
    }
}
