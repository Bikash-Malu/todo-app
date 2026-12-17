using AzureApp.Data;
using AzureApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzureApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll() =>
        await db.Todos.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoItem>> Get(int id) =>
        await db.Todos.FindAsync(id) is { } todo ? todo : NotFound();

    [HttpPost]
    public async Task<ActionResult<TodoItem>> Create(TodoItem input)
    {
        input.Id = 0;
        input.CreatedAt = DateTime.UtcNow;
        db.Todos.Add(input);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TodoItem input)
    {
        var todo = await db.Todos.FindAsync(id);
        if (todo is null) return NotFound();
        todo.Title = input.Title;
        todo.Description = input.Description;
        todo.IsCompleted = input.IsCompleted;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var todo = await db.Todos.FindAsync(id);
        if (todo is null) return NotFound();
        db.Todos.Remove(todo);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
