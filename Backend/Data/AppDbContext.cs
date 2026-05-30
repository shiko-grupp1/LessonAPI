using LessonAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace LessonAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Lesson>().HasData(
                new Lesson { Id = 1, Title = "HTML", Duration = "10 min", Locked = false },
                new Lesson { Id = 2, Title = "CSS", Duration = "15 min", Locked = false },
                new Lesson { Id = 3, Title = "JavaScript", Duration = "20 min", Locked = true },
                new Lesson { Id = 4, Title = "React", Duration = "25 min", Locked = true },
                new Lesson { Id = 5, Title = "ASP.NET Core", Duration = "30 min", Locked = true }
            );
        }
    }
}