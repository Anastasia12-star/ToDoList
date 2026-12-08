using Microsoft.EntityFrameworkCore;
using ToDoList.Models;

namespace TodoList.Data;

public class AppDbContext : DbContext
{
    public DbSet<TodoTask> Tasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=todolist.db");
    }
}
