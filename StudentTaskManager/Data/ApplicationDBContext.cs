using Microsoft.EntityFrameworkCore;
using StudentTaskManager.Models;

namespace StudentTaskManager.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) 
            : base(options)
        { 
        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
