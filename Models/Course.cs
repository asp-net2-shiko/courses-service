namespace CoursesService.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}
