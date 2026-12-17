using AzureApp.Controllers;
using AzureApp.Data;
using AzureApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzureApp.Tests;

public class TodosControllerTests
{
    private static AppDbContext NewDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task Create_SavesTodoAndReturnsCreated()
    {
        using var db = NewDb();
        var controller = new TodosController(db);

        var result = await controller.Create(new TodoItem { Title = "Learn Azure" });

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var todo = Assert.IsType<TodoItem>(created.Value);
        Assert.True(todo.Id > 0);
        Assert.Equal(1, await db.Todos.CountAsync());
    }

    [Fact]
    public async Task GetAll_ReturnsAllTodos()
    {
        using var db = NewDb();
        db.Todos.AddRange(new TodoItem { Title = "A" }, new TodoItem { Title = "B" });
        await db.SaveChangesAsync();

        var result = await new TodosController(db).GetAll();

        Assert.Equal(2, result.Value!.Count());
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNotFound()
    {
        using var db = NewDb();

        var result = await new TodosController(db).Get(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Update_ChangesFields()
    {
        using var db = NewDb();
        db.Todos.Add(new TodoItem { Title = "Old" });
        await db.SaveChangesAsync();
        var id = db.Todos.Single().Id;

        var result = await new TodosController(db).Update(id, new TodoItem { Title = "New", IsCompleted = true });

        Assert.IsType<NoContentResult>(result);
        var saved = await db.Todos.SingleAsync();
        Assert.Equal("New", saved.Title);
        Assert.True(saved.IsCompleted);
    }

    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        using var db = NewDb();

        var result = await new TodosController(db).Update(42, new TodoItem { Title = "x" });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_RemovesTodo()
    {
        using var db = NewDb();
        db.Todos.Add(new TodoItem { Title = "Bye" });
        await db.SaveChangesAsync();
        var id = db.Todos.Single().Id;

        var result = await new TodosController(db).Delete(id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(db.Todos);
    }

    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        using var db = NewDb();

        var result = await new TodosController(db).Delete(42);

        Assert.IsType<NotFoundResult>(result);
    }
}
