using FluentAssertions;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentProjectWithAngular.Controllers;
using StudentProjectWithAngular.Data;
using StudentProjectWithAngular.DTOS;
using StudentProjectWithAngular.Models;

namespace StudentDemoProjectWithTestCases.Tests
{
    public class StudentsControllerTest : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly StudentsController _controller;

        // This constructor is run before each test, ensuring a clean slate.
        public StudentsControllerTest()
        {
            // 1. Set up the In-Memory Database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB for each test run
                .Options;

            _context = new ApplicationDbContext(options);

            // 2. Seed the database with test data
            SeedDatabase();

            // 3. Create the controller instance
            _controller = new StudentsController(_context);
        }

        private void SeedDatabase()
        {
            var students = new List<Student>
        {
            new Student { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@test.com", EnrollmentDate = DateTime.UtcNow },
            new Student { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@test.com", EnrollmentDate = DateTime.UtcNow }
        };
            _context.Students.AddRange(students);
            _context.SaveChanges();
        }

        // This is run after each test to clean up.
        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // --- GET: api/Students ---
        [Fact]
        public async Task GetStudents_ShouldReturnAllStudents()
        {
            // Arrange (Done in constructor)

            // Act
            var result = await _controller.GetStudents();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedStudents = okResult.Value.Should().BeAssignableTo<IEnumerable<StudentDto>>().Subject;
            returnedStudents.Count().Should().Be(2);
        }

        // --- GET: api/Students/5 ---
        [Fact]
        public async Task GetStudent_WithValidId_ShouldReturnStudent()
        {
            // Arrange
            var studentId = 1;

            // Act
            var result = await _controller.GetStudent(studentId);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var student = okResult.Value.Should().BeOfType<StudentDto>().Subject;
            student.Id.Should().Be(studentId);
            student.FirstName.Should().Be("John");
        }

        [Fact]
        public async Task GetStudent_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var invalidStudentId = 99;

            // Act
            var result = await _controller.GetStudent(invalidStudentId);

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        // --- POST: api/Students ---
        [Fact]
        public async Task PostStudent_WithValidData_ShouldCreateStudent()
        {
            // Arrange
            var newStudentDto = new StudentDto(0, "Peter", "Jones", "peter.jones@test.com", DateTime.UtcNow.AddYears(-20), DateTime.UtcNow, "123", "a", "78", "c");

            // Act
            var result = await _controller.PostStudent(newStudentDto);

            // Assert
            var createdAtActionResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var createdStudentValue = createdAtActionResult?.Value?.GetType().GetProperty("student")?.GetValue(createdAtActionResult.Value, null);
            var createdStudent = createdStudentValue.Should().BeOfType<StudentDto>().Subject;

            createdStudent.Id.Should().NotBe(0); // Should have a new ID from the DB
            createdStudent.FirstName.Should().Be("Peter");

            // Verify it was actually saved to the database
            var studentInDb = await _context.Students.FindAsync(createdStudent.Id);
            studentInDb.Should().NotBeNull();
            studentInDb.Email.Should().Be("peter.jones@test.com");
        }

        [Fact]
        public async Task PostStudent_WithDuplicateEmail_ShouldReturnConflict()
        {
            // Arrange
            var duplicateStudentDto = new StudentDto(0, "Duplicate", "User", "john.doe@test.com", DateTime.UtcNow, DateTime.UtcNow, "123", "a", "b", "c");
            var result = await _controller.PostStudent(duplicateStudentDto);

            // Assert
            // We now expect a 409 Conflict result because our new check will catch it.
            result.Result.Should().BeOfType<ConflictObjectResult>();

            // Optional: Verify no new student was actually added
            _context.Students.Count().Should().Be(2);

            await Task.CompletedTask; // This test is better as an integration test.
        }

        // --- PUT: api/Students/5 ---
        [Fact]
        public async Task PutStudent_WithMismatchedId_ShouldReturnBadRequest()
        {
            // Arrange
            var studentDto = new StudentDto(1, "John", "Doe Updated", "john.doe@test.com", DateTime.UtcNow, DateTime.UtcNow, "123", "a", "b", "c");
            var wrongId = 99;

            // Act
            var result = await _controller.PutStudent(wrongId, studentDto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task PutStudent_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var studentDto = new StudentDto(99, "Non", "Existent", "non.existent@test.com", DateTime.UtcNow, DateTime.UtcNow, "123", "a", "b", "c");
            var nonExistentId = 99;

            // Act
            var result = await _controller.PutStudent(nonExistentId, studentDto);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task PutStudent_WithValidData_ShouldUpdateStudent()
        {
            // Arrange
            var studentId = 1;
            var updatedDto = new StudentDto(studentId, "John", "Doe-Updated", "john.doe.new@test.com", DateTime.UtcNow, DateTime.UtcNow, "123", "a", "b", "c");

            // Act
            var result = await _controller.PutStudent(studentId, updatedDto);

            // Assert
            result.Should().BeOfType<OkObjectResult>();

            // Verify the update in the database
            var updatedStudentInDb = await _context.Students.FindAsync(studentId);
            updatedStudentInDb.Should().NotBeNull();
            updatedStudentInDb.LastName.Should().Be("Doe-Updated");
            updatedStudentInDb.Email.Should().Be("john.doe.new@test.com");
        }

        // --- DELETE: api/Students/5 ---
        [Fact]
        public async Task DeleteStudent_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var invalidId = 99;

            // Act
            var result = await _controller.DeleteStudent(invalidId);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task DeleteStudent_WithValidId_ShouldDeleteStudent()
        {
            // Arrange
            var studentIdToDelete = 1;

            // Act
            var result = await _controller.DeleteStudent(studentIdToDelete);

            // Assert
            result.Should().BeOfType<OkObjectResult>();

            // Verify it was removed from the database
            var studentInDb = await _context.Students.FindAsync(studentIdToDelete);
            studentInDb.Should().BeNull();
            _context.Students.Count().Should().Be(1); // Initially there were 2
        }
    }
}
