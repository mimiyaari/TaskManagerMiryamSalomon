using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Models;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _taskService;

        public TasksController(TaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public ActionResult<List<TaskItem>> Get()
        {
            return _taskService.GetAll();
        }
[HttpGet("{id}")]
public ActionResult<TaskItem> GetById(int id)
{
    var task = _taskService.GetById(id);
    if (task == null)
        return NotFound();
    return task;
}
        [HttpPost]
        public ActionResult<TaskItem> Post([FromBody] TaskItem task)
        {
            var newTask = _taskService.Add(task);
            return CreatedAtAction(nameof(Get), new { id = newTask.Id }, newTask);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] TaskItem task)
        {
            var updated = _taskService.Update(id, task);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _taskService.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}