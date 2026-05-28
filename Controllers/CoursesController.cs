using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoursesService.Data;
using CoursesService.Models;

namespace CoursesService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly CourseDbContext _db;

    public CoursesController(CourseDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Course>>> GetAll()
    {
        return await _db.Courses.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Course>> GetById(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null) return NotFound();
        return course;
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<List<Course>>> GetByCategory(string category)
    {
        return await _db.Courses
            .Where(c => c.Category.ToLower() == category.ToLower())
            .ToListAsync();
    }
}
