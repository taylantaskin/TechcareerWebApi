using Microsoft.AspNetCore.Mvc;
using TechcareerWebApi.Data;
using TechcareerWebApi.DTOs;
using TechcareerWebApi.Entities;

namespace TechcareerWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LessonController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LessonController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("CreateLesson")]
        public async Task<IActionResult> CreateLesson(LessonDTO lessonDTO)
        {
            Lesson lesson = new()
            {
                Title = lessonDTO.Title,
                Content = lessonDTO.Content,
                VideoUrl = lessonDTO.VideoUrl,
                CourseId = lessonDTO.CourseId, // Dersi bir kursa bağlıyoruz
                CreatedDate = DateTime.Now
            };

            await _context.Lessons.AddAsync(lesson);
            
            if (await _context.SaveChangesAsync() > 0)
            {
                return Ok(lessonDTO);
            }

            return BadRequest();
        }
    }
}