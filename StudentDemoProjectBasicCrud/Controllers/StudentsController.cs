using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDemoProjectBasicCrud.Data;
using StudentDemoProjectBasicCrud.Models;

namespace StudentDemoProjectBasicCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Students
        // Returns a list of all students.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // GET: api/Students/5
        // Returns a single student by their ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                // Returns a standard 404 Not Found response if the student doesn't exist.
                return NotFound();
            }

            return Ok(student);
        }

        // PUT: api/Students/5
        // Updates an existing student.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, Student student)
        {
            // Checks if the ID in the URL matches the ID in the request body.
            if (id != student.Id)
            {
                // Returns a standard 400 Bad Request response.
                return BadRequest("Student ID mismatch.");
            }

            // This tells Entity Framework to track the student object and its modifications.
            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // This handles the case where the student might have been deleted by another user.
                if (!StudentExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // Returns a standard 204 No Content response, which is a common practice for successful updates.
            return NoContent();
        }

        // POST: api/Students
        // Creates a new student.
        [HttpPost]
        public async Task<ActionResult<Student>> PostStudent(Student student)
        {
            // Add the new student to the context.
            _context.Students.Add(student);
            // Save the changes to the database, which will generate the new ID.
            await _context.SaveChangesAsync();

            // Returns a standard 201 Created response.
            // This is the correct RESTful way to indicate a resource has been created.
            // It includes a 'Location' header pointing to the new student's URL.
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        // DELETE: api/Students/5
        // Deletes a student by their ID.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                // Returns 404 Not Found if the student to be deleted doesn't exist.
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            // Returns a standard 204 No Content response to indicate successful deletion.
            return NoContent();
        }

        // Private helper method to check if a student exists.
        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}