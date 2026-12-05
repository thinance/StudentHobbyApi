using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentHobbyApi.Data;
using StudentHobbyApi.Models;

namespace StudentHobbyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HobbiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HobbiesController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Get one hobby or the first five hobbies
        [HttpGet]
        public async Task<IActionResult> Get(int? id = null)
        {
            if (id == null || id == 0)
            {
                var hobbies = await _context.Hobbies
                    .OrderBy(h => h.Id)
                    .Take(5)
                    .ToListAsync();

                return Ok(hobbies);
            }

            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null)
            {
                return NotFound();
            }

            return Ok(hobby);
        }

        // CREATE: Add a new hobby
        [HttpPost]
        public async Task<IActionResult> Post(Hobby hobby)
        {
            hobby.Id = 0;

            _context.Hobbies.Add(hobby);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(Get),
                new { id = hobby.Id },
                hobby);
        }

        // UPDATE: Modify an existing hobby
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Hobby hobby)
        {
            var existingHobby =
                await _context.Hobbies.FindAsync(id);

            if (existingHobby == null)
            {
                return NotFound();
            }

            existingHobby.HobbyName = hobby.HobbyName;
            existingHobby.Category = hobby.Category;
            existingHobby.HoursPerWeek = hobby.HoursPerWeek;
            existingHobby.SkillLevel = hobby.SkillLevel;
            existingHobby.Description = hobby.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: Remove a hobby
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null)
            {
                return NotFound();
            }

            _context.Hobbies.Remove(hobby);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}