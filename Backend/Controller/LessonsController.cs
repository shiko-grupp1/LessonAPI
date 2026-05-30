using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LessonAPI.Data;

namespace LessonAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LessonsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LessonsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLessons()
        {
            var lessons = await _context.Lessons.ToListAsync();
            return Ok(lessons);
        }
    }
}