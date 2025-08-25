# Student Demo Project: Object-to-Object Mapping with AutoMapper

This document provides a detailed explanation of the `StudentDempProjectWithMappings` project. It refactors the basic CRUD API to use **AutoMapper**, a popular library for object-to-object mapping, to simplify and clean up the code.

## 1. Project Overview

This project demonstrates a powerful technique for making your controller code cleaner, more maintainable, and less repetitive. Instead of manually writing code to copy data from your entities to your DTOs (and vice-versa), you can use a library like AutoMapper to handle it automatically.

The key concepts covered are:
-   **The Problem of Manual Mapping**: Understanding why writing manual mapping code is tedious and error-prone.
-   **Integrating AutoMapper**: Adding the AutoMapper library to an ASP.NET Core project.
-   **Creating Mapping Profiles**: Configuring AutoMapper to understand how to map between your `Student` entity and `StudentDto`.
-   **Using `IMapper` in a Controller**: Injecting the `IMapper` service and using it to perform mappings in your controller actions.

## 2. What is Object-to-Object Mapping?

In many applications, you have different object models for different layers. For example:
-   **Domain Models (Entities)**: These represent the objects in your database (e.g., the `Student` class).
-   **Data Transfer Objects (DTOs)**: These represent the data as it's sent to or received from a client (e.g., the `StudentDto` class).

Often, these two models are very similar, and you need to copy data from one to the other.

**Manual Mapping (The "Old" Way):**
```csharp
// Manually copying properties from a Student entity to a StudentDto
var studentDto = new StudentDto
{
    Id = student.Id,
    FirstName = student.FirstName,
    LastName = student.LastName,
    Email = student.Email,
    // ... and so on for every property
};
```
This is repetitive, boring, and easy to get wrong. If you add a new property to your `Student` class, you have to remember to update the mapping code in every place it's used.

**AutoMapper (The "New" Way):**
```csharp
// Let AutoMapper do the work
var studentDto = _mapper.Map<StudentDto>(student);
```
This is clean, concise, and less error-prone.

## 3. NuGet Packages

This project introduces one new key NuGet package:

| Package      | Version | Purpose                                                                                                 |
| ------------ | ------- | ------------------------------------------------------------------------------------------------------- |
| `AutoMapper` | 13.0.1  | An object-to-object mapping library that helps you write clean and maintainable code by automating mappings. |

It also includes the same packages as the previous projects for EF Core and Swagger.

### How to Install the Packages
```bash
dotnet restore
```

## 4. How AutoMapper is Configured

AutoMapper is configured in two main places: a `MappingProfile` class and `Program.cs`.

### `Mappers/MappingProfile.cs`

This file tells AutoMapper how to map between your objects.

```csharp
using AutoMapper;
using StudentDempProjectWithMappings.DTOS;
using StudentDempProjectWithMappings.Models;

namespace StudentDempProjectWithMappings.Mappers
{
    // A mapping profile inherits from AutoMapper.Profile
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // This line creates a map from the Student entity to the StudentDto.
            // This is used when you are GETTING data to send to the client.
            CreateMap<Student, StudentDto>();

            // This line creates a map from the StudentDto to the Student entity.
            // This is used when you are CREATING or UPDATING a student from client data.
            CreateMap<StudentDto, Student>();
        }
    }
}
```
Because the property names in `Student` and `StudentDto` are identical, this is all the configuration AutoMapper needs. It will automatically map `student.FirstName` to `studentDto.FirstName`, and so on, by convention.

### `Program.cs`

This file registers AutoMapper with the application's dependency injection system.

```csharp
// ...
// This line does two things:
// 1. It adds the AutoMapper services (like IMapper) to the DI container.
// 2. It scans the specified assembly (the one containing MappingProfile) for
//    any classes that inherit from Profile and registers their mapping configurations.
builder.Services.AddAutoMapper(typeof(MappingProfile));
// ...
```

## 5. Code Explanation

### `Controllers/StudentsController.cs`

The controller is now much simpler and cleaner because the manual mapping logic has been removed.

```csharp
using AutoMapper; // Import the AutoMapper namespace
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
        // A private field to hold the AutoMapper instance.
        private readonly IMapper _mapper;

        // Inject the IMapper service into the constructor.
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
            // Use AutoMapper to map the list of entities to a list of DTOs.
            var studentDtos = _mapper.Map<IEnumerable<StudentDto>>(students);
            return Ok(studentDtos);
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) { return NotFound(); }
            // Use AutoMapper to map the single entity to a DTO.
            return Ok(_mapper.Map<StudentDto>(student));
        }

        // PUT: api/Students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, StudentDto studentDto)
        {
            if (id != studentDto.Id) { return BadRequest("Student ID mismatch."); }

            var studentInDb = await _context.Students.FindAsync(id);
            if (studentInDb == null) { return NotFound("Student not found."); }

            // Use AutoMapper to map the DTO properties onto the existing, tracked entity.
            // This is very efficient as it updates the entity that EF Core is already tracking.
            _mapper.Map(studentDto, studentInDb);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/Students
        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(StudentDto createStudentDto)
        {
            // Use AutoMapper to map the incoming DTO to a new Student entity.
            var student = _mapper.Map<Student>(createStudentDto);

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // Map the newly created entity (with its new ID) back to a DTO for the response.
            var studentDto = _mapper.Map<StudentDto>(student);

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentDto);
        }

        // DELETE is unchanged as it doesn't involve mapping.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) { return NotFound(); }
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
```
As you can see, the controller actions are now much more focused on their primary responsibility (handling HTTP requests and interacting with the database) and are not cluttered with repetitive mapping code.
