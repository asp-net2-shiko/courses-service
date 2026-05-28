using Microsoft.EntityFrameworkCore;
using CoursesService.Models;

namespace CoursesService.Data;

public class CourseDbContext : DbContext
{
    public CourseDbContext(DbContextOptions<CourseDbContext> options) : base(options) { }

    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "Foundations of Digital Marketing", Description = "Learn the basics of digital marketing", Level = "Beginner", DurationMinutes = 76, Rating = 5.0, ReviewCount = 264, Instructor = "John Smith", Category = "Marketing" },
            new Course { Id = 2, Title = "Design Accessibility", Description = "Learn to design for all users", Level = "Advanced", DurationMinutes = 72, Rating = 4.8, ReviewCount = 189, Instructor = "Sarah Johnson", Category = "Design" },
            new Course { Id = 3, Title = "Figma for Beginner", Description = "Get started with Figma design tool", Level = "Intermediate", DurationMinutes = 96, Rating = 4.9, ReviewCount = 312, Instructor = "Mike Chen", Category = "Design" },
            new Course { Id = 4, Title = "Frontend Development", Description = "Build modern web interfaces", Level = "Intermediate", DurationMinutes = 84, Rating = 4.7, ReviewCount = 156, Instructor = "Emma Davis", Category = "Development" },
            new Course { Id = 5, Title = "Framer Design", Description = "Advanced prototyping with Framer", Level = "Advanced", DurationMinutes = 132, Rating = 4.6, ReviewCount = 98, Instructor = "Alex Wilson", Category = "Design" }
        );
    }
}
