using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include ve ToListAsync için şart
using TechcareerWebApi.Data;
using TechcareerWebApi.DTOs;
using TechcareerWebApi.Entities;

namespace TechcareerWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("CreateCourse")]
        public async Task<IActionResult> CreateCourse(CourseDTO courseDTO)
        {
            Course course = new()
            {
                Title = courseDTO.Title,
                Description = courseDTO.Description,
                Price = courseDTO.Price,
                ImageUrl = courseDTO.ImageUrl,
                CreatedUserId = courseDTO.CreatedUserId,
                CreatedDate = DateTime.Now
            };

            await _context.Courses.AddAsync(course);
            
            if (await _context.SaveChangesAsync() > 0)
            {
                return Ok(courseDTO);
            }

            return BadRequest();
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            // Kursları dersleriyle (Lessons) beraber getirir
            var courses = await _context.Courses.Include(x => x.Lessons).ToListAsync();
            return Ok(courses);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetCourse([FromRoute] Guid Id)
        {
            var course = await _context.Courses
                .Include(x => x.Lessons)
                .FirstOrDefaultAsync(x => x.Id == Id);

            if (course != null) return Ok(course);
            return NotFound();
        }
    }
}