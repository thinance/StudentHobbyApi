using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentHobbyApi.Data;
using StudentHobbyApi.Models;

namespace StudentHobbyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Get one student or the first five students
        [HttpGet]
        public async Task<IActionResult> Get(int? id = null)
        {
            if (id == null || id == 0)
            {
                var students = await _context.Students
                    .OrderBy(s => s.Id)
                    .Take(5)
                    .ToListAsync();

                return Ok(students);
            }

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        // CREATE: Add a new student
        [HttpPost]
        public async Task<IActionResult> Post(Student student)
        {
            student.Id = 0;

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(Get),
                new { id = student.Id },
                student);
        }

        // UPDATE: Modify an existing student
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Student student)
        {
            var existingStudent =
                await _context.Students.FindAsync(id);

            if (existingStudent == null)
            {
                return NotFound();
            }

            existingStudent.FullName = student.FullName;
            existingStudent.CollegeProgram = student.CollegeProgram;
            existingStudent.YearInProgram = student.YearInProgram;
            existingStudent.FavoriteMajorCourse =
                student.FavoriteMajorCourse;
            existingStudent.FavoriteElectiveCourse =
                student.FavoriteElectiveCourse;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: Remove a student
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}