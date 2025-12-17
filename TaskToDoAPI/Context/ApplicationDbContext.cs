using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TaskToDoAPI.Models;

namespace TaskToDoAPI.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

        public DbSet<TaskToDo> todoTasks { get; set; }
        public DbSet<TaskCategory> taskCategories { get; set; }
    }

}