# Student Demo Project: Activity Logging with Serilog

This document provides a detailed explanation of the `StudentDemoProjectWithActivityLogger` project. It demonstrates how to integrate a powerful third-party logging library, **Serilog**, into an ASP.NET Core Web API to record detailed activity logs.

## 1. Project Overview

This project focuses on robust logging, which is essential for monitoring the health of an application, debugging issues, and auditing activities. The key concepts covered are:

-   **Integrating Serilog**: Replacing the built-in ASP.NET Core logger with Serilog.
-   **Configuring Sinks**: Setting up Serilog to write logs to multiple destinations (the console and a rolling file).
-   **Structured Logging**: Writing logs in a structured format (like JSON) that makes them easy to search, filter, and analyze.
-   **Request Logging**: Automatically logging details about every HTTP request that comes into the API.

## 2. .NET Version

This project is built using **.NET 8.0**.

### How to Install .NET 8.0

You can download the .NET 8.0 SDK from the official website:

[https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

## 3. NuGet Packages

This project introduces several new NuGet packages for Serilog:

| Package                 | Version | Purpose                                                                 |
| ----------------------- | ------- | ----------------------------------------------------------------------- |
| `Serilog.AspNetCore`    | 9.0.0   | Provides integration between Serilog and ASP.NET Core.                  |
| `Serilog.Sinks.Console` | 6.0.0   | A Serilog "sink" that writes log events to the console.                 |
| `Serilog.Sinks.File`    | 7.0.0   | A Serilog sink that writes log events to a file.                        |

It also includes the same packages as the previous projects for EF Core and Swagger.

### How to Install the Packages

```bash
dotnet restore
```

## 4. How Logging is Configured

The logging system is configured in two main places: `Program.cs` and `appsettings.json`.

### `Program.cs`

This file sets up Serilog as the logging provider for the application.

```csharp
// Import the Serilog namespace.
using Serilog;

// Create a simple "bootstrap" logger at the very start. This is to log any
// errors that might happen during the application's startup process itself.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ... (other services)

    // Tell the application host to use Serilog as its logging provider.
    builder.Host.UseSerilog((context, services, configuration) => configuration
        // Read configuration settings from appsettings.json.
        .ReadFrom.Configuration(context.Configuration)
        // Read services from the dependency injection container.
        .ReadFrom.Services(services)
        // Enrich logs with additional context, like the request ID.
        .Enrich.FromLogContext());

    // ... (other services)

    var app = builder.Build();

    // Add the Serilog request logging middleware. This will automatically log
    // information about every HTTP request (e.g., path, method, status code).
    app.UseSerilogRequestLogging();

    // ... (middleware pipeline)

    app.Run();
}
catch(Exception ex)
{
    // If a fatal error occurs during startup, log it.
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shut down complete");
    // Ensure all logs are written before the application closes.
    Log.CloseAndFlush();
}
```

### `appsettings.json`

This file contains the detailed configuration for Serilog, including the sinks.

```json
{
  // ...
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.Hosting.Lifetime": "Information"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      {
        "Name": "File",
        "Args": {
          "path": "Logs/student-api-log-.txt",
          "rollingInterval": "Day",
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ]
  },
  // ...
}
```

-   **`Serilog:MinimumLevel`**: This sets the minimum level of logs that will be processed. In this case, it's "Information".
-   **`Serilog:WriteTo`**: This array configures the sinks (where the logs are written).
    -   **`Console`**: Writes logs to the console.
    -   **`File`**: Writes logs to a file.
        -   **`path`**: The path to the log file. `Logs/student-api-log-.txt` will create a file in a `Logs` directory with the date appended, e.g., `student-api-log-20231027.txt`.
        -   **`rollingInterval`**: `Day` means that a new log file will be created every day.
        -   **`outputTemplate`**: This defines the format of each log message.

## 5. How to View the Logs

The activity logs are **not** stored in the database. Instead, they are written to two places:

1.  **The Console**: When you run the application, you will see the logs printed in the console window.
2.  **Log Files**: The application will create a `Logs` directory in the project's root folder. Inside this directory, you will find text files containing the logs for each day.

## 6. Code Explanation

### `Controllers/StudentsController.cs`

The controller is updated to use the `ILogger` interface to write logs.

```csharp
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    // A private field to hold the logger instance.
    private readonly ILogger<StudentsController> _logger;

    // ILogger is injected into the constructor via dependency injection.
    public StudentsController(ApplicationDbContext context, ILogger<StudentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/Students/5
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetStudent(int id)
    {
        // This is an example of structured logging. Instead of just logging a string,
        // we provide a message template and the values to be substituted.
        // This allows Serilog to capture the 'StudentId' as a separate piece of data,
        // which makes the logs much easier to search and filter.
        _logger.LogInformation("Fetching student with ID: {StudentId}", id);

        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            // Log a warning for expected "not found" scenarios.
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
        // ...
        try
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation("Successfully updated student with ID: {StudentId}", id);
        }
        catch (Exception ex)
        {
            // Log actual errors and exceptions if something goes wrong.
            _logger.LogError(ex, "An error occurred while updating student with ID: {StudentId}", id);
            return StatusCode(500, "An internal server error occurred.");
        }
        // ...
    }
}
```

### Log Levels

The code uses different log levels to indicate the severity of the event:

-   `LogInformation`: For general information about the application's state.
-   `LogWarning`: For unexpected events that are not critical errors.
-   `LogError`: For errors and exceptions that prevent an operation from completing.
-   `LogFatal`: For critical errors that cause the application to crash.
