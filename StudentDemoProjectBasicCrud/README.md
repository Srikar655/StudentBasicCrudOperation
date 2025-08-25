# Student Demo Project: Basic CRUD Operations

This document provides a detailed explanation of the `StudentDemoProjectBasicCrud` project. It's a simple ASP.NET Core Web API that demonstrates basic Create, Read, Update, and Delete (CRUD) operations for a `Student` entity.

## 1. Project Overview

This project is a great starting point for understanding the fundamentals of building a RESTful API with ASP.NET Core. It covers essential concepts like:

-   Setting up a web API project.
-   Connecting to a MySQL database using Entity Framework Core.
-   Implementing CRUD operations in a controller.
-   Using Data Transfer Objects (DTOs) to shape the data exposed by the API.
-   Configuring Cross-Origin Resource Sharing (CORS) to allow requests from web applications.
-   Generating API documentation with Swagger.

## 2. .NET Version

This project is built using **.NET 8.0**.

### How to Install .NET 8.0

To run this project, you need to have the .NET 8.0 SDK installed on your machine. You can download it from the official Microsoft website:

[https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

Follow the installation instructions for your operating system (Windows, macOS, or Linux). After installation, you can verify the version by opening a terminal or command prompt and running:

```bash
dotnet --version
```

## 3. NuGet Packages

This project uses several NuGet packages to provide additional functionality. Here's a list of the packages and their purpose:

| Package                               | Version | Purpose                                                                                                                                                                                                                                                                 |
| ------------------------------------- | ------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Microsoft.EntityFrameworkCore`       | 8.0.0   | This is the main package for Entity Framework Core (EF Core), which is an object-relational mapper (O/RM) that enables .NET developers to work with a database using .NET objects.                                                                                         |
| `Microsoft.EntityFrameworkCore.Design`| 8.0.0   | This package contains the design-time components for EF Core. It's used for tasks like creating database migrations and scaffolding a `DbContext` and entity types from a database.                                                                                        |
| `Microsoft.EntityFrameworkCore.Tools` | 8.0.0   | This package provides command-line tools for EF Core. These tools are used for design-time development tasks, such as managing migrations and updating the database.                                                                                                        |
| `Pomelo.EntityFrameworkCore.MySql`    | 8.0.0   | This is a third-party database provider that allows EF Core to connect to a MySQL or MariaDB database.                                                                                                                                                                    |
| `Swashbuckle.AspNetCore`              | 6.6.2   | This package provides tools for generating Swagger/OpenAPI documentation for your API. Swagger is a language-agnostic specification for describing REST APIs, and it comes with a UI that allows you to explore and test your API endpoints directly from the browser. |

### How to Install the Packages

The packages are already listed in the `.csproj` file. When you build the project for the first time, the .NET SDK will automatically restore (download and install) these packages. If you need to do it manually, you can run the following command in the project's root directory:

```bash
dotnet restore
```

## 4. Database Configuration

The project is configured to work with a MySQL database. The connection string is stored in the `appsettings.json` file.

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=studentdb;user=root;password=password"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

-   **`ConnectionStrings:DefaultConnection`**: This is the connection string for the MySQL database. You need to update the `server`, `port`, `database`, `user`, and `password` values to match your MySQL server configuration.

### How to Set Up the Database

1.  **Install MySQL**: If you don't have MySQL installed, you can download it from the official website: [https://dev.mysql.com/downloads/](https://dev.mysql.com/downloads/)

2.  **Create a Database**: Create a new database in your MySQL server with the name you specified in the connection string (e.g., `studentdb`).

3.  **Apply Migrations**: This project uses EF Core migrations to create and update the database schema. To apply the migrations and create the `Students` table, run the following commands in the project's root directory:

    ```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```

    -   `dotnet ef migrations add InitialCreate`: This command creates a new migration named `InitialCreate`. A migration is a file that contains the code to create or update the database schema.
    -   `dotnet ef database update`: This command applies the pending migrations to the database.

## 5. API Endpoints

The `StudentsController` provides the following API endpoints for managing students:

| Method | URL              | Description                |
| ------ | ---------------- | -------------------------- |
| `GET`  | `/api/Students`  | Get a list of all students.|
| `GET`  | `/api/Students/{id}` | Get a single student by ID.|
| `POST` | `/api/Students`  | Create a new student.      |
| `PUT`  | `/api/Students/{id}` | Update an existing student.|
| `DELETE`| `/api/Students/{id}` | Delete a student by ID.    |

You can use a tool like Postman or the Swagger UI (available at `/swagger` when the application is running) to test these endpoints.

## 6. Code Explanation

This section provides a line-by-line explanation of the main files in the project.

### `Program.cs`

This is the entry point of the application. It's where the application is configured and started.

```csharp
// Import necessary namespaces.
using Microsoft.EntityFrameworkCore;
using StudentDemoProjectBasicCrud.Data;

// Create a new web application builder. This is the starting point for configuring the application.
var builder = WebApplication.CreateBuilder(args);

// Add services to the container. This is where you register your application's services
// for dependency injection.

// Register the ApplicationDbContext with the dependency injection container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    // Configure the DbContext to use MySQL.
    options.UseMySql(
        // Get the connection string from the appsettings.json file.
        builder.Configuration.GetConnectionString("DefaultConnection"),
        // Automatically detect the server version.
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")
    )
));

// Configure Cross-Origin Resource Sharing (CORS).
builder.Services.AddCors(options =>
{
    // Define a new CORS policy named "AllowAnyApp".
    options.AddPolicy("AllowAnyApp", policy =>
    {
        // Allow requests from any origin (any domain).
        policy.AllowAnyOrigin()
              // Allow any HTTP header in the request.
              .AllowAnyHeader()
              // Allow any HTTP method (GET, POST, PUT, DELETE, etc.).
              .AllowAnyMethod();
    });
});

// Add support for controllers. This registers the controller services with the DI container.
builder.Services.AddControllers();

// Add support for API Explorer, which is used by Swagger to generate API documentation.
builder.Services.AddEndpointsApiExplorer();

// Add Swagger services to the DI container.
builder.Services.AddSwaggerGen();

// Build the application. This creates an instance of the web application.
var app = builder.Build();

// Use the "AllowAnyApp" CORS policy that we defined earlier.
app.UseCors("AllowAnyApp");

// Configure the HTTP request pipeline. This defines how the application responds to HTTP requests.

// If the application is running in the development environment...
if (app.Environment.IsDevelopment())
{
    // ...enable the Swagger middleware. This serves the generated Swagger JSON file.
    app.UseSwagger();
    // ...enable the Swagger UI middleware. This serves the Swagger UI, which is a user-friendly
    // interface for exploring the API.
    app.UseSwaggerUI();
}

// Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Enable authorization middleware. While we don't have authorization in this project,
// it's good practice to include this middleware.
app.UseAuthorization();

// Map the controller routes. This connects the API endpoints in our controllers to the
// application's routing system.
app.MapControllers();

// Run the application. This starts the web server and begins listening for HTTP requests.
app.Run();
```

### `Data/ApplicationDbContext.cs`

This file defines the database context, which is the bridge between our .NET objects and the database.

```csharp
// Import necessary namespaces.
using Microsoft.EntityFrameworkCore;
using StudentDemoProjectBasicCrud.Models;

namespace StudentDemoProjectBasicCrud.Data
{
    // Define the ApplicationDbContext class, which inherits from DbContext.
    public class ApplicationDbContext : DbContext
    {
        // This is the constructor for the ApplicationDbContext. It takes DbContextOptions
        // as a parameter, which allows us to configure the context (e.g., specify the
        // database provider and connection string).
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // This DbSet<Student> property represents the "Students" table in the database.
        // EF Core will use this property to query and save instances of the Student class.
        public DbSet<Student> Students { get; set; }

        // This method is called by EF Core when it's creating the model. We can use it
        // to configure the entity types and their relationships.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Call the base method to ensure that any default configuration is applied.
            base.OnModelCreating(modelBuilder);

            // Configure the Student entity.
            modelBuilder.Entity<Student>(entity =>
            {
                // Set the primary key for the Student entity.
                entity.HasKey(e => e.Id);
                // Configure the Id property to be auto-generated by the database when a new
                // student is added.
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                // Create a unique index on the Email property. This ensures that no two
                // students can have the same email address.
                entity.HasIndex(e => e.Email).IsUnique();
            });
        }
    }
}
```

### `Models/Student.cs`

This file defines the `Student` entity, which represents a student in our application.

```csharp
// Import the namespace for data annotations.
using System.ComponentModel.DataAnnotations;

namespace StudentDemoProjectBasicCrud.Models
{
    // Define the Student class. This is a POCO (Plain Old CLR Object).
    public class Student
    {
        // The unique identifier for the student. This is the primary key.
        public int Id { get; set; }

        // The [Required] attribute specifies that this property must have a value.
        [Required]
        // The [StringLength(50)] attribute specifies that the maximum length of this string is 50 characters.
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        // The [EmailAddress] attribute validates that the value is a valid email address format.
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set; }

        [Required]
        // The [Phone] attribute validates that the value is a valid phone number format.
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FatherName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string FatherPhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
    }
}
```

### `DTOS/StudentDto.cs`

This file defines the `StudentDto` record, which is used to transfer student data between the client and the server.

```csharp
// Import the namespace for data annotations.
using System.ComponentModel.DataAnnotations;

namespace StudentDemoProjectBasicCrud.DTOS
{
    // Define the StudentDto as a record. Records are immutable by default, which makes
    // them a good choice for DTOs.
    public record StudentDto
    (
        // The ID of the student.
        int Id,

        // The first name of the student.
        [Required]
        [StringLength(50)]
        string FirstName,

        // The last name of the student.
        [Required]
        [StringLength(50)]
        string LastName,

        // The email address of the student.
        [Required]
        [EmailAddress]
        [StringLength(100)]
        string Email,

        // The date of birth of the student.
        [Required]
        DateTime DateOfBirth,

        // The enrollment date of the student.
        [Required]
        DateTime EnrollmentDate,

        // The phone number of the student.
        [Required]
        [StringLength(20)]
        string PhoneNumber,

        // The father's name of the student.
        [Required]
        [StringLength(50)]
        string FatherName,

        // The father's phone number of the student.
        [Required]
        [Phone]
        string FatherPhoneNumber,

        // The address of the student.
        [StringLength(200)]
        [Required]
        string Address
    );
}
```

### `Controllers/StudentsController.cs`

This file defines the `StudentsController`, which handles the API requests related to students.

```csharp
// Import necessary namespaces.
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDemoProjectBasicCrud.Data;
using StudentDemoProjectBasicCrud.Models;
using StudentDemoProjectBasicCrud.DTOS;

namespace StudentDemoProjectBasicCrud.Controllers
{
    // The [Route("api/[controller]")] attribute defines the route for this controller.
    // "[controller]" will be replaced with the controller's name ("Students").
    [Route("api/[controller]")]
    // The [ApiController] attribute enables API-specific features, such as automatic
    // model validation and HTTP 400 responses for invalid models.
    [ApiController]
    public class StudentsController : ControllerBase
    {
        // A private, read-only field to hold the database context.
        private readonly ApplicationDbContext _context;

        // The constructor for the controller. It uses dependency injection to get an
        // instance of the ApplicationDbContext.
        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Students
        // This method handles GET requests to /api/Students.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            // Asynchronously get all students from the database.
            var students = await _context.Students.ToListAsync();
            // Map the list of Student entities to a list of StudentDto objects.
            var studentDtos = students.Select(student => ToStudentDto(student)).ToList();
            // Return a 200 OK response with the list of students.
            return Ok(studentDtos);
        }

        // GET: api/Students/5
        // This method handles GET requests to /api/Students/{id}.
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            // Asynchronously find a student by their ID.
            var student = await _context.Students.FindAsync(id);

            // If the student is not found...
            if (student == null)
            {
                // ...return a 404 Not Found response.
                return NotFound();
            }

            // Return a 200 OK response with the student's data.
            return Ok(ToStudentDto(student));
        }

        // PUT: api/Students/5
        // This method handles PUT requests to /api/Students/{id}.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, StudentDto studentDto)
        {
            // Check if the ID in the URL matches the ID in the request body.
            if (id != studentDto.Id)
            {
                // If they don't match, return a 400 Bad Request response.
                return BadRequest("Student ID mismatch.");
            }

            // Find the student in the database.
            var studentInDb = await _context.Students.FindAsync(id);

            // If the student is not found...
            if (studentInDb == null)
            {
                // ...return a 404 Not Found response.
                return NotFound("Student not found.");
            }

            // Update the properties of the student entity with the values from the DTO.
            studentInDb.FirstName = studentDto.FirstName;
            studentInDb.LastName = studentDto.LastName;
            studentInDb.Email = studentDto.Email;
            studentInDb.DateOfBirth = studentDto.DateOfBirth;
            studentInDb.EnrollmentDate = studentDto.EnrollmentDate;
            studentInDb.PhoneNumber = studentDto.PhoneNumber;
            studentInDb.FatherName = studentDto.FatherName;
            studentInDb.FatherPhoneNumber = studentDto.FatherPhoneNumber;
            studentInDb.Address = studentDto.Address;

            // Save the changes to the database.
            await _context.SaveChangesAsync();

            // Return a 204 No Content response, which indicates that the request was
            // successful but there's no content to return.
            return NoContent();
        }

        // POST: api/Students
        // This method handles POST requests to /api/Students.
        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(StudentDto createStudentDto)
        {
            // Create a new Student entity from the DTO.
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

            // Add the new student to the database context.
            _context.Students.Add(student);
            // Save the changes to the database.
            await _context.SaveChangesAsync();

            // Map the newly created Student entity to a StudentDto.
            var studentDto = ToStudentDto(student);

            // Return a 201 Created response. This includes a "Location" header with the
            // URL of the newly created resource, and the resource itself in the response body.
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentDto);
        }

        // DELETE: api/Students/5
        // This method handles DELETE requests to /api/Students/{id}.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            // Find the student in the database.
            var student = await _context.Students.FindAsync(id);
            // If the student is not found...
            if (student == null)
            {
                // ...return a 404 Not Found response.
                return NotFound();
            }

            // Remove the student from the database context.
            _context.Students.Remove(student);
            // Save the changes to the database.
            await _context.SaveChangesAsync();

            // Return a 204 No Content response.
            return NoContent();
        }

        // This is a private helper method to map a Student entity to a StudentDto.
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
```

## 7. Concepts

### Data Transfer Objects (DTOs)

A Data Transfer Object (DTO) is an object that carries data between processes. In this project, we use `StudentDto` to transfer student data between the client and the server.

**Why use DTOs?**

-   **Separation of Concerns**: DTOs help to decouple the internal representation of your data (the domain model, `Student`) from the external representation (the API contract, `StudentDto`).
-   **Security**: You can use DTOs to control which data is exposed to the client. For example, you might not want to expose sensitive information like a password hash.
-   **Flexibility**: You can shape the DTO to fit the needs of the client, even if it's different from the structure of your domain model.

### Dependency Injection (DI)

Dependency Injection is a design pattern in which an object or function receives other objects or functions that it depends on. ASP.NET Core has a built-in DI container that manages the creation and lifetime of services.

In this project, we use DI to inject the `ApplicationDbContext` into the `StudentsController`:

```csharp
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentsController(ApplicationDbContext context)
    {
        _context = context;
    }
    // ...
}
```

This is an example of **constructor injection**. When an instance of `StudentsController` is created, the DI container provides an instance of `ApplicationDbContext`. This makes the controller more testable and easier to maintain, as it doesn't have to create its own dependencies.
