using Microsoft.EntityFrameworkCore;

namespace TasksAPIProject.DBConection
{
    public class TasksAppContext : DbContext
    {
        public TasksAppContext(DbContextOptions<TasksAppContext> options) : base(options)
        {
        }

        public DbSet<Models.Tarefa> Tarefas { get; set; }
    }
}
