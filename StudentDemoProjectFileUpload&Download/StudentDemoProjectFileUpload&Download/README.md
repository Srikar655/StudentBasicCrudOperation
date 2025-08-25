# Student Demo Project: File Upload & Download

This document provides a detailed explanation of the `StudentDemoProjectFileUpload&Download` project. It extends the basic CRUD API by adding functionality for uploading and downloading a student's profile picture.

## 1. Project Overview

This project builds upon the basic CRUD operations and introduces file handling in an ASP.NET Core Web API. It demonstrates:

-   How to upload files using `IFormFile`.
-   How to store files in a database as a byte array.
-   How to download files from the API.
-   How to generate a URL for downloading a file.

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

This project uses the same NuGet packages as the basic CRUD project:

| Package                               | Version | Purpose                                                                                                                                                                                                                                                                 |
| ------------------------------------- | ------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Microsoft.EntityFrameworkCore`       | 8.0.0   | The main package for Entity Framework Core (EF Core).                                                                                                                                                                                                                   |
| `Microsoft.EntityFrameworkCore.Design`| 8.0.0   | Contains the design-time components for EF Core.                                                                                                                                                                                                                        |
| `Microsoft.EntityFrameworkCore.Tools` | 8.0.0   | Provides command-line tools for EF Core.                                                                                                                                                                                                                                |
| `Pomelo.EntityFrameworkCore.MySql`    | 8.0.0   | A third-party database provider that allows EF Core to connect to a MySQL or MariaDB database.                                                                                                                                                                            |
| `Swashbuckle.AspNetCore`              | 6.6.2   | Provides tools for generating Swagger/OpenAPI documentation for your API.                                                                                                                                                                                                 |

### How to Install the Packages

The packages are already listed in the `.csproj` file. You can restore them by running:

```bash
dotnet restore
```

## 4. Database Configuration

The database configuration is the same as in the basic CRUD project. You need to have a MySQL database and update the connection string in `appsettings.json`.

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=studentdb_filedemo;user=root;password=password"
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

### How to Set Up the Database

1.  **Install MySQL**.
2.  **Create a new database** (e.g., `studentdb_filedemo`).
3.  **Apply Migrations**:

    ```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```

## 5. API Endpoints

This project includes all the endpoints from the basic CRUD project, plus two new endpoints for file handling:

| Method | URL                                | Description                                       |
| ------ | ---------------------------------- | ------------------------------------------------- |
| `POST` | `/api/Students/with-picture`       | Create a new student with a profile picture.      |
| `GET`  | `/api/Students/{id}/profile-picture`| Download the profile picture for a student.       |

## 6. Code Explanation

This section highlights the changes and additions for file handling.

### `Models/Student.cs`

The `Student` model has been extended with three new properties to store the profile picture information.

```csharp
public class Student
{
    // ... (other properties)

    // Stores the binary content of the profile picture.
    // The '?' indicates that this property is nullable, meaning a student
    // might not have a profile picture.
    public byte[]? ProfilePicture { get; set; }

    // Stores the original file name of the uploaded picture (e.g., "my_photo.jpg").
    public string? ProfilePictureFileName { get; set; }

    // Stores the MIME type of the picture (e.g., "image/jpeg"). This is important
    // for the browser to correctly render the file when it's downloaded.
    public string? ProfilePictureContentType { get; set; }
}
```

### `DTOS/StudentDto.cs`

The `StudentDto` has a new property to hold the URL for downloading the profile picture.

```csharp
public record StudentDto
(
    // ... (other properties)

    // This property will contain a URL that the client can use to download the
    // student's profile picture. It's nullable because a student might not
    // have a picture.
    string? ProfilePictureUrl
);
```

### `Controllers/StudentsController.cs`

The controller has been updated with new actions and logic for file handling.

```csharp
// ... (usings and class definition)

// POST: api/Students/with-picture
// This action creates a new student and uploads a profile picture.
[HttpPost("with-picture")]
// The [FromForm] attribute tells the framework to bind the DTO from form data,
// which is necessary for file uploads.
public async Task<ActionResult<StudentDto>> PostStudentWithPicture([FromForm] StudentDto createStudentDto, IFormFile? profilePictureFile)
{
    // Map the DTO to the Student entity
    var student = new Student
    {
        // ... (property mappings)
    };

    // Check if a file was uploaded.
    if (profilePictureFile != null && profilePictureFile.Length > 0)
    {
        // Create a MemoryStream to read the file into.
        using (var memoryStream = new MemoryStream())
        {
            // Asynchronously copy the file's content to the memory stream.
            await profilePictureFile.CopyToAsync(memoryStream);
            // Convert the memory stream to a byte array and store it.
            student.ProfilePicture = memoryStream.ToArray();
        }

        // Store the file name and content type.
        student.ProfilePictureFileName = profilePictureFile.FileName;
        student.ProfilePictureContentType = profilePictureFile.ContentType;
    }

    // Add the new student to the context and save to the database.
    _context.Students.Add(student);
    await _context.SaveChangesAsync();

    // Map the created student back to a DTO, including the picture URL.
    var studentDto = ToStudentDto(student);

    // Return a 201 Created response.
    return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, studentDto);
}

// GET: api/Students/5/profile-picture
// This action downloads the profile picture for a specific student.
[HttpGet("{id}/profile-picture")]
public async Task<IActionResult> DownloadProfilePicture(int id)
{
    // Find the student in the database.
    var student = await _context.Students.FindAsync(id);

    // If the student or their picture doesn't exist, return 404 Not Found.
    if (student == null || student.ProfilePicture == null || student.ProfilePictureContentType == null)
    {
        return NotFound();
    }

    // Return the file. The File() method is a convenient way to send a file
    // back to the client. It takes the file content (byte array), the content
    // type, and the file name as parameters.
    return File(student.ProfilePicture, student.ProfilePictureContentType, student.ProfilePictureFileName);
}

// Private helper method to map a Student entity to a StudentDto.
private StudentDto ToStudentDto(Student student)
{
    return new StudentDto(
        // ... (other properties)
        ProfilePictureUrl: student.ProfilePicture != null
            // If a profile picture exists, generate a URL to the DownloadProfilePicture action.
            // Url.Action() is a helper method that creates a URL based on the action name,
            // controller name, route values, and protocol.
            ? Url.Action(nameof(DownloadProfilePicture), "Students", new { id = student.Id }, Request.Scheme)
            // If no picture exists, the URL is null.
            : null
    );
}
```

## 7. How File Upload and Download Works

### File Upload

1.  **Client-Side**: The client (e.g., a web browser or a mobile app) sends a `POST` request to the `/api/Students/with-picture` endpoint. This request must have a `Content-Type` of `multipart/form-data`. The request body contains the student's data as form fields and the profile picture as a file.

2.  **Server-Side**:
    -   ASP.NET Core's model binding system reads the form data and populates the `createStudentDto` object.
    -   The uploaded file is made available as an `IFormFile` object, `profilePictureFile`. `IFormFile` provides access to the file's content, name, size, and content type.
    -   The code reads the file's content into a `byte[]` and stores it in the `Student` entity.
    -   The file name and content type are also saved.
    -   The `Student` entity is then saved to the database.

### File Download

1.  **Client-Side**: When a client requests a student's data (e.g., by calling `GET /api/Students/{id}`), the server responds with a `StudentDto` object. This DTO contains a `profilePictureUrl` property, which looks something like this: `https://localhost:7123/api/Students/1/profile-picture`.

2.  **Client-Side (again)**: The client can then use this URL to download the image. For example, in a web browser, you could use this URL as the `src` for an `<img>` tag.

3.  **Server-Side**:
    -   When the server receives a `GET` request to the profile picture URL, the `DownloadProfilePicture` action is executed.
    -   It retrieves the student's data, including the `ProfilePicture` byte array and the content type.
    -   The `File()` helper method in the controller creates a `FileContentResult`, which is an `IActionResult` that writes a file to the response.
    -   The browser receives the file content along with the `Content-Type` and `Content-Disposition` headers, which tell it how to handle the file (e.g., display it as an image).
