using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDemoProjectWithActivityLogger.Data;
using StudentDemoProjectWithActivityLogger.Models;
using StudentDemoProjectWithActivityLogger.DTOS;

namespace StudentDemoProjectWithActivityLogger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentsController> _logger; // NEW: Add logger field

        // NEW: Inject ILogger via the constructor
        public StudentsController(ApplicationDbContext context, ILogger<StudentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            // NEW: Log the start of an operation
            _logger.LogInformation("Fetching all students.");
            var students = await _context.Students.ToListAsync();
            var studentDtos = students.Select(student => ToStudentDto(student)).ToList();
            return Ok(studentDtos);
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            // NEW: Use structured logging for searchable logs
            _logger.LogInformation("Fetching student with ID: {StudentId}", id);

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                // NEW: Log a warning for expected "not found" scenarios
                _logger.LogWarning("Student with ID: {StudentId} was not found.", id);
                return NotFound();
            }

            _logger.LogInformation("Successfully found student with ID: {StudentId}", id);
            return Ok(ToStudentDto(student));
        }

        // PUT: api/Students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, StudentDto studentDto)
        {
            if (id != studentDto.Id)
            {
                _logger.LogWarning("Bad request: Route ID {RouteId} does not match body ID {BodyId}", id, studentDto.Id);
                return BadRequest("Student ID mismatch.");
            }

            var studentInDb = await _context.Students.FindAsync(id);

            if (studentInDb == null)
            {
                _logger.LogWarning("Update failed. Student with ID: {StudentId} not found.", id);
                return NotFound("Student not found.");
            }

            // Update properties...
            studentInDb.FirstName = studentDto.FirstName;
            studentInDb.LastName = studentDto.LastName;
            studentInDb.Email = studentDto.Email;
            studentInDb.DateOfBirth = studentDto.DateOfBirth;
            studentInDb.EnrollmentDate = studentDto.EnrollmentDate;
            studentInDb.PhoneNumber = studentDto.PhoneNumber;
            studentInDb.FatherName = studentDto.FatherName;
            studentInDb.FatherPhoneNumber = studentDto.FatherPhoneNumber;
            studentInDb.Address = studentDto.Address;

            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Successfully updated student with ID: {StudentId}", id);
            }
            catch (Exception ex)
            {
                // NEW: Log actual errors/exceptions if something goes wrong.
                _logger.LogError(ex, "An error occurred while updating student with ID: {StudentId}", id);
                return StatusCode(500, "An internal server error occurred.");
            }

            return NoContent();
        }

        // POST: api/Students
        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(StudentDto createStudentDto)
        {
            _logger.LogInformation("Attempting to create a new student.");
            var student = new Student
            {
                FirstName = createStudentDto.FirstName,
                LastName = createStudentDto.LastName,
                Email = createStudentDto.Email,
                DateOfBirth = createStudentDto.DateOfBirth,
                EnrollmentDate = createStudentDto.EnrollmentDate,
                PhoneNumber = createStudentDto.PhoneNumber,
                FatherName = createStudentDto.FatherName,
                FatherPhoneNumber = createStudentDto.FatherPhoneNumber,
                Address = createStudentDto.Address
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // NEW: Log the success and the new ID created
            _logger.LogInformation("Successfully created new student with ID: {StudentId}", student.Id);

            var studentDto = ToStudentDto(student);
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentDto);
        }

        // DELETE: api/Students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            _logger.LogInformation("Attempting to delete student with ID: {StudentId}", id);
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Deletion failed. Student with ID: {StudentId} not found.", id);
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Successfully deleted student with ID: {StudentId}", id);
            return NoContent();
        }

        // Private helper method...
        private static StudentDto ToStudentDto(Student student)
        {
            // ... no changes needed here ...
            return new StudentDto(student.Id, student.FirstName, student.LastName, student.Email, student.DateOfBirth, student.EnrollmentDate, student.PhoneNumber, student.FatherName, student.FatherPhoneNumber, student.Address);
        }
    }
}