using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Models;

namespace TaskManager.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private static List<TodoItem> tasks = new List<TodoItem>
    {
        // new TodoItem
        // {
        //     Id = 1,
        //     Title = "Learn C#",
        //     Description = "Understand C# fundamentals",
        //     IsCompleted = false
        // }
    };

    [HttpGet]
    public IActionResult GetTasks()
    {
        return Ok(tasks);
    }

    [HttpPost]
    public IActionResult CreateTask(TodoItem newTask)
    {
        newTask.Id = tasks.Count + 1;
        newTask.CreatedAt = DateTime.UtcNow;

        tasks.Add(newTask);

        return CreatedAtAction(
            nameof(GetTasks),
            newTask
        );
    }

    [HttpPut("{id}")]
    public IActionResult UpdateTask(int id, TodoItem updatedTask)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return NotFound();
        }

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.IsCompleted = updatedTask.IsCompleted;

        return Ok(task);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteTask(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return NotFound();
        }

        tasks.Remove(task);

        return NoContent();
    }
}