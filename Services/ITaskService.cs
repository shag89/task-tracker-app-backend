using MyTaskApplication.Dtos;

namespace MyTaskApplication.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskReadDto>> GetAllAsync();
        Task<TaskReadDto?> GetByIdAsync(int id);
        Task<TaskReadDto> CreateAsync(TaskCreateDto dto);
        Task<TaskUpdateDto?> UpdateAsync(int id, TaskUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleCompletionAsync(int id);
    }
}
