using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyTaskApplication.Dtos;
using MyTaskApplication.Services;

namespace MyTaskApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet("GetAllTasks")]
        public async Task<IActionResult> GetAllTasks()
        {
            var result = await _taskService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("GetTaskById/{id}")]
        public async Task<IActionResult> GetTaskById([FromRoute]int id)
        {
            var result = await _taskService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("CreateTask")]
        public async Task<IActionResult> CreateTask([FromBody] TaskCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _taskService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetTaskById), new { id = created.Id },created);
        }

        [HttpPut("UpdateTask/{id}")]
        public async Task<IActionResult> UpdateTask([FromRoute]int id, [FromBody] TaskUpdateDto dto)
        {
            if (ModelState.IsValid &&  id == dto.Id)
            {
                var success = await _taskService.UpdateAsync(id, dto);
                return success != null ? NoContent() : NotFound("Updation Failed");
               
            }
            return BadRequest(ModelState);


        }

        [HttpDelete("DeleteTask/{id}")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            var success = await _taskService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpPatch("toggleTask/{id}")]
        public async Task<IActionResult> Toggle([FromRoute]int id)
        {
            var success = await _taskService.ToggleCompletionAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
