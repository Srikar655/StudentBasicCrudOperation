using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Trace;
using StudentProjectWithAngular.Data;
using StudentProjectWithAngular.DTOS;
using StudentProjectWithAngular.Models;
using System.Diagnostics; // Required for Activity, ActivityEvent, and ActivityStatusCode

namespace StudentProjectWithAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            // Start a new Activity. The 'using' statement ensures it's always stopped.
            using var activity = Instrumentation.ActivitySource.StartActivity("Get all students");

            activity?.AddEvent(new ActivityEvent("Fetching students from database."));

            var students = await _context.Students.ToListAsync();

            var studentDtos = students.Select(s => new StudentDto
            (
                s.Id, s.FirstName, s.LastName, s.Email, s.DateOfBirth, s.EnrollmentDate,
                s.PhoneNumber, s.FatherName, s.FatherPhoneNumber, s.Address
            )).ToList();

            // Add a "tag" (metadata) to the activity. This is useful for querying traces.
            activity?.SetTag("students.count", studentDtos.Count);

            return Ok(studentDtos);
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            using var activity = Instrumentation.ActivitySource.StartActivity("Get student by ID");
            activity?.SetTag("student.id", id); // Tag the activity with the requested ID

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                // Mark the activity as having an error if the student is not found.
                activity?.SetStatus(ActivityStatusCode.Error, $"Student with ID {id} not found.");
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            activity?.AddEvent(new ActivityEvent("Student found successfully."));

            var studentDto = new StudentDto
            (
                student.Id, student.FirstName, student.LastName, student.Email, student.DateOfBirth,
                student.EnrollmentDate, student.PhoneNumber, student.FatherName, student.FatherPhoneNumber, student.Address
            );

            return Ok(studentDto);
        }

        // PUT: api/Students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, StudentDto studentDto)
        {
            using var activity = Instrumentation.ActivitySource.StartActivity("Update student");
            activity?.SetTag("student.id", id);

            if (id != studentDto.Id)
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Student ID mismatch.");
                return BadRequest(new { message = "Student ID mismatch." });
            }

            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Student not found for update.");
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            // Map DTO → Entity
            activity?.AddEvent(new ActivityEvent("Mapping DTO to entity for update."));
            existingStudent.FirstName = studentDto.FirstName;
            existingStudent.LastName = studentDto.LastName;
            existingStudent.Email = studentDto.Email;
            existingStudent.DateOfBirth = studentDto.DateOfBirth;
            existingStudent.EnrollmentDate = studentDto.EnrollmentDate;
            existingStudent.PhoneNumber = studentDto.PhoneNumber;
            existingStudent.FatherName = studentDto.FatherName;
            existingStudent.FatherPhoneNumber = studentDto.FatherPhoneNumber;
            existingStudent.Address = studentDto.Address;

            try
            {
                await _context.SaveChangesAsync();
                activity?.AddEvent(new ActivityEvent("Student updated successfully in database."));
                return Ok(new { message = "Student updated successfully.", student = studentDto });
            }
            catch (Exception ex)
            {
                // This is the modern way to record exceptions in traces.
                activity?.RecordException(ex);
                activity?.SetStatus(ActivityStatusCode.Error, "An error occurred during database update.");

                if (ex is DbUpdateConcurrencyException)
                {
                    if (!StudentExists(id))
                    {
                        return NotFound(new { message = $"Student with ID {id} not found." });
                    }
                    throw; // Re-throw if it's a concurrency issue you can't handle here
                }

                if (ex is DbUpdateException dbEx && dbEx.InnerException?.Message.Contains("Duplicate entry") == true)
                {
                    return Conflict(new { message = "A student with this email already exists." });
                }

                return StatusCode(500, new { message = "An error occurred while updating the student." });
            }
        }

        // POST: api/Students
        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(StudentDto studentDto)
        {
            using var activity = Instrumentation.ActivitySource.StartActivity("Create new student");
            activity?.SetTag("student.email", studentDto.Email);
            if (await _context.Students.AnyAsync(s => s.Email == studentDto.Email))
            {
                return Conflict(new { message = "A student with this email already exists." });
            }
            var student = new Student
            {
                FirstName = studentDto.FirstName,
                LastName = studentDto.LastName,
                Email = studentDto.Email,
                DateOfBirth = studentDto.DateOfBirth,
                EnrollmentDate = studentDto.EnrollmentDate,
                PhoneNumber = studentDto.PhoneNumber,
                FatherName = studentDto.FatherName,
                FatherPhoneNumber = studentDto.FatherPhoneNumber,
                Address = studentDto.Address
            };

            _context.Students.Add(student);

            try
            {
                await _context.SaveChangesAsync();

                // Now that the student is saved, we have the new ID. Add it to the trace.
                activity?.SetTag("student.id", student.Id);
                activity?.AddEvent(new ActivityEvent("New student saved to database."));

                var resultDto = new StudentDto
                (
                    student.Id, student.FirstName, student.LastName, student.Email, student.DateOfBirth,
                    student.EnrollmentDate, student.PhoneNumber, student.FatherName, student.FatherPhoneNumber, student.Address
                );

                return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, new { message = "Student created successfully.", student = resultDto });
            }
            catch (DbUpdateException ex)
            {
                activity?.RecordException(ex);
                activity?.SetStatus(ActivityStatusCode.Error, "Failed to create student due to a database error.");

                if (ex.InnerException != null && ex.InnerException.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new { message = "A student with this email already exists." });
                }
                return StatusCode(500, new { message = "An error occurred while creating the student." });
            }
        }

        // DELETE: api/Students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            using var activity = Instrumentation.ActivitySource.StartActivity("Delete student");
            activity?.SetTag("student.id", id);

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Student to be deleted was not found.");
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            activity?.AddEvent(new ActivityEvent("Student successfully deleted from database."));

            var studentDto = new StudentDto
            (
                student.Id, student.FirstName, student.LastName, student.Email, student.DateOfBirth,
                student.EnrollmentDate, student.PhoneNumber, student.FatherName, student.FatherPhoneNumber, student.Address
            );

            return Ok(new { message = "Student deleted successfully.", student = studentDto });
        }

        private bool StudentExists(int id)
        {
            // Note: We don't typically instrument private helper methods unless they are complex
            // and perform significant work, like another I/O call.
            return _context.Students.Any(e => e.Id == id);
        }
    }
}