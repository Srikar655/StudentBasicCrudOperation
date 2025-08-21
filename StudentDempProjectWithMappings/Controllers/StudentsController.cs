using AutoMapper; // Add this using directive
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDempProjectWithMappings.Data;
using StudentDempProjectWithMappings.Models;
using StudentDempProjectWithMappings.DTOS;

namespace StudentDempProjectWithMappings.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper; // The AutoMapper instance

        // Inject IMapper into the constructor
        public StudentsController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            // Use AutoMapper to map the list of entities to a list of DTOs
            var studentDtos = _mapper.Map<IEnumerable<StudentDto>>(students);
            return Ok(studentDtos);
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }
            // Use AutoMapper to map the single entity to a DTO
            return Ok(_mapper.Map<StudentDto>(student));
        }

        // PUT: api/Students/5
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

            // Use AutoMapper to map the DTO properties onto the existing, tracked entity
            _mapper.Map(studentDto, studentInDb);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Students
        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(StudentDto createStudentDto)
        {
            // Use AutoMapper to map the incoming DTO to a new Student entity
            var student = _mapper.Map<Student>(createStudentDto);

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // Map the newly created entity (with its new ID) back to a DTO for the response
            var studentDto = _mapper.Map<StudentDto>(student);

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentDto);
        }

        // DELETE: api/Students/5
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

    }
}