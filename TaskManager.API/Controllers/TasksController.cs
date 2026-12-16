
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Data;
using TaskManager.API.Models;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/tasks
    [HttpGet]
    public async Task<IActionResult> GetTasks()
    {
        var tasks = await _context.TodoItems.ToListAsync();

        return Ok(tasks);
    }

    // GET: api/tasks/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTaskById(int id)
    {
        var task = await _context.TodoItems.FindAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<IActionResult> CreateTask(TodoItem newTask)
    {
        newTask.Id = 0;
        newTask.CreatedAt = DateTime.UtcNow;

        _context.TodoItems.Add(newTask);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetTaskById),
            new { id = newTask.Id },
            newTask
        );
    }

    // PUT: api/tasks/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, TodoItem updatedTask)
    {
        var task = await _context.TodoItems.FindAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.IsCompleted = updatedTask.IsCompleted;

        await _context.SaveChangesAsync();

        return Ok(task);
    }

    // DELETE: api/tasks/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _context.TodoItems.FindAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        _context.TodoItems.Remove(task);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
