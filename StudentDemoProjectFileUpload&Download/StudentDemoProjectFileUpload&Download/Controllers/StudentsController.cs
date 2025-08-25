using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDemoProjectFileUpload_Download.Data;
using StudentDemoProjectFileUpload_Download.Models;
using StudentDemoProjectFileUpload_Download.DTOS; // Make sure to add this using directive

namespace StudentDemoProjectFileUpload_Download.Controllers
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
        // In your StudentsController.cs

        // POST: api/Students/with-picture
        // Creates a new student and uploads a profile picture simultaneously.
        [HttpPost("with-picture")]
        public async Task<ActionResult<StudentDto>> PostStudentWithPicture([FromForm] StudentDto createStudentDto, IFormFile? profilePictureFile)
        {
            // Map the DTO to the Student entity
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

            // Handle the file upload
            if (profilePictureFile != null && profilePictureFile.Length > 0)
            {
                // Read the file into a byte array
                using (var memoryStream = new MemoryStream())
                {
                    await profilePictureFile.CopyToAsync(memoryStream);
                    student.ProfilePicture = memoryStream.ToArray();
                }

                // Store the file name and content type
                student.ProfilePictureFileName = profilePictureFile.FileName;
                student.ProfilePictureContentType = profilePictureFile.ContentType;
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // Map the created student back to a DTO, including the new picture URL
            var studentDto = ToStudentDto(student);

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentDto);
        }


        // GET: api/Students/5/profile-picture
        // Downloads the profile picture for a specific student.
        [HttpGet("{id}/profile-picture")]
        public async Task<IActionResult> DownloadProfilePicture(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null || student.ProfilePicture == null || student.ProfilePictureContentType == null)
            {
                return NotFound();
            }

            // Return the file bytes with the correct content type and file name
            return File(student.ProfilePicture, student.ProfilePictureContentType, student.ProfilePictureFileName);
        }
        // Private helper method to map a Student entity to a StudentDto.
        private StudentDto ToStudentDto(Student student)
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
                student.Address,
                ProfilePictureUrl: student.ProfilePicture != null
                    ? Url.Action(nameof(DownloadProfilePicture), "Students", new { id = student.Id }, Request.Scheme)
                    : null
            );
        }
    }
}