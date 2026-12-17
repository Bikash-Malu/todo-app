using AzureApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AzureApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> Todos => Set<TodoItem>();
}
