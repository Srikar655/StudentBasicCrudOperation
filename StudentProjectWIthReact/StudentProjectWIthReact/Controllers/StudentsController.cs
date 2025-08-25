using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentProjectWIthReact.Data;
using StudentProjectWIthReact.DTOS;
using StudentProjectWIthReact.Models;

namespace StudentProjectWIthReact.Controllers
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
            var students = await _context.Students.ToListAsync();

            var studentDtos = students.Select(s => new StudentDto
            (
                s.Id,
                s.FirstName,
                s.LastName,
                s.Email,
                s.DateOfBirth,
                s.EnrollmentDate,
                s.PhoneNumber,
                s.FatherName,
                s.FatherPhoneNumber,
                s.Address
            )).ToList();

            return Ok(studentDtos);
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            var studentDto = new StudentDto
            (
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

            return Ok(studentDto);
        }

        // PUT: api/Students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, StudentDto studentDto)
        {
            if (id != studentDto.Id)
            {
                return BadRequest(new { message = "Student ID mismatch." });
            }

            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            // Map DTO → Entity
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
                return Ok(new { message = "Student updated successfully.", student = studentDto });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(id))
                {
                    return NotFound(new { message = $"Student with ID {id} not found." });
                }
                throw;
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("Duplicate entry") == true)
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
            // Ignore Id for new student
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

                // Map Entity → DTO for response
                var resultDto = new StudentDto
                (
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

                return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, new { message = "Student created successfully.", student = resultDto });
            }
            catch (DbUpdateException ex)
            {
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
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            // Map Entity → DTO
            var studentDto = new StudentDto
            (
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

            return Ok(new { message = "Student deleted successfully.", student = studentDto });
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
