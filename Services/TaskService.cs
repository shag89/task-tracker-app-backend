using Microsoft.EntityFrameworkCore;
using MyTaskApplication.Common;
using MyTaskApplication.Data;
using MyTaskApplication.Dtos;
using MyTaskApplication.Model;

namespace MyTaskApplication.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _dbContext;
        public TaskService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<TaskReadDto> CreateAsync(TaskCreateDto dto)
        {
            var task = new TaskItem
            {
                TaskTitle = dto.TaskTitle,
                Description = dto.Description,
                Status = CommonEnum.Status.Pending.ToString(),
                Priority = dto.Priority,
                Created = DateTime.Now,
            };

            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();

            return new TaskReadDto
            {
                Id = task.Id,
                TaskTitle = task.TaskTitle,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                CreatedAt = task.Created
            };

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _dbContext.Tasks.FindAsync(id);
            if(task == null)
                return false;

            _dbContext.Tasks.Remove(task);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaskReadDto>> GetAllAsync()
        {
            return await _dbContext.Tasks.OrderByDescending(t => t.Created)
                .Select(t => new TaskReadDto {
                    Id = t.Id,
                    TaskTitle = t.TaskTitle,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    CreatedAt = t.Created

                }).ToListAsync();
        }

        public async Task<TaskReadDto?> GetByIdAsync(int id)
        {
           var task = await _dbContext.Tasks.FindAsync(id);
            if (task == null) { 
                return null;
            }

            return new TaskReadDto {

                Id = task.Id,
                TaskTitle = task.TaskTitle,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                CreatedAt = task.Created
            };
        }

        public async Task<bool> ToggleCompletionAsync(int id)
        {
            var task = await _dbContext.Tasks.FindAsync(id);
            if (task == null)
                return false;

            task.Status = task.Status.ToString() == CommonEnum.Status.Pending.ToString() ? CommonEnum.Status.Completed.ToString() : CommonEnum.Status.Pending.ToString();
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<TaskUpdateDto?> UpdateAsync(int id, TaskUpdateDto dto)
        {

            var task = await _dbContext.Tasks.FindAsync(id);
            if (task == null) {
                return null;
            }

            task.TaskTitle = dto.TaskTitle;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.Priority = dto.Priority;

            await _dbContext.SaveChangesAsync();
            return dto;
        }
    }
}
