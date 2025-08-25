using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDemoProjectPagination_Sorting.Data;
using StudentDemoProjectPagination_Sorting.Models;
using StudentDemoProjectPagination_Sorting.DTOS; // Make sure to add this using directive

namespace StudentDemoProjectPagination_Sorting.Controllers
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
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            var studentDtos = students.Select(student => ToStudentDto(student)).ToList();
            return Ok(studentDtos);
        }

        // GET: api/Students/5
        // Returns a single student by their ID.
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(ToStudentDto(student));
        }

        // PUT: api/Students/5
        // Updates an existing student.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, StudentDto studentDto)
        {
            if (id != studentDto.Id)
            {
                return BadRequest("Student ID mismatch.");
            }

            var studentInDb = await _context.Students.FindAsync(id);

            if (studentInDb == null)
            {
                return NotFound("Student not found.");
            }

            // Update the properties of the tracked entity from the DTO.
            studentInDb.FirstName = studentDto.FirstName;
            studentInDb.LastName = studentDto.LastName;
            studentInDb.Email = studentDto.Email;
            studentInDb.DateOfBirth = studentDto.DateOfBirth;
            studentInDb.EnrollmentDate = studentDto.EnrollmentDate;
            studentInDb.PhoneNumber = studentDto.PhoneNumber;
            studentInDb.FatherName = studentDto.FatherName;
            studentInDb.FatherPhoneNumber = studentDto.FatherPhoneNumber;
            studentInDb.Address = studentDto.Address;

            // Save the changes without the explicit try-catch block.
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Students
        // Creates a new student.
        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(StudentDto createStudentDto)
        {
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

            var studentDto = ToStudentDto(student);

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentDto);
        }

        // DELETE: api/Students/5
        // Deletes a student by their ID.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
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
        // GET: api/Students/query
        // Provides server-side pagination and sorting capabilities.
        [HttpGet("query")]
        public async Task<ActionResult<PagedResult<StudentDto>>> GetStudentsWithQuery(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortColumn = "FirstName",
            [FromQuery] string? sortOrder = "asc")
        {
            // Start with IQueryable to build the query dynamically
            IQueryable<Student> query = _context.Students.AsQueryable();

            // Apply Sorting
            if (string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(sortColumn, "LastName", StringComparison.OrdinalIgnoreCase))
                    query = query.OrderByDescending(s => s.LastName);
                else if (string.Equals(sortColumn, "Email", StringComparison.OrdinalIgnoreCase))
                    query = query.OrderByDescending(s => s.Email);
                else // Default sort
                    query = query.OrderByDescending(s => s.FirstName);
            }
            else // Default to ascending
            {
                if (string.Equals(sortColumn, "LastName", StringComparison.OrdinalIgnoreCase))
                    query = query.OrderBy(s => s.LastName);
                else if (string.Equals(sortColumn, "Email", StringComparison.OrdinalIgnoreCase))
                    query = query.OrderBy(s => s.Email);
                else // Default sort
                    query = query.OrderBy(s => s.FirstName);
            }

            // Get total count before applying pagination for metadata
            var totalCount = await query.CountAsync();

            // Apply Pagination
            var pagedStudents = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Map the final list of entities to our StudentDto record
            var studentDtos = pagedStudents.Select(student => ToStudentDto(student)).ToList();

            // Create the paginated result using our PagedResult record
            var result = new PagedResult<StudentDto>(studentDtos, pageNumber, pageSize, totalCount);

            return Ok(result);
        }

        // Private helper method to map a Student entity to a StudentDto.
        private static StudentDto ToStudentDto(Student student)
        {
            return new StudentDto(
                student.Id,
                student.FirstName,
                student.LastName,
                student.Email,
                student.DateOfBirth,
                student.EnrollmentDate,
                student.PhoneNumber,
                student.FatherName,
                student.FatherPhoneNumber,
                student.Address
            );
        }
    }
}