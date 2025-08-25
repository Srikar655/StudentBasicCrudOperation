# Student Project with Angular: API with JWT and OpenTelemetry

This document provides a detailed explanation of the `StudentProjectWithAngular` project. This is an advanced ASP.NET Core Web API that not only includes a complete JWT-based authentication and authorization system but also integrates **OpenTelemetry** for observability. It's designed to serve as a robust backend for a modern frontend application, such as one built with Angular.

## 1. Project Architecture

This project is designed as a **decoupled backend**, just like the React project.
-   The **ASP.NET Core API** handles business logic, data storage, and authentication.
-   The **Angular Frontend** (expected to run separately) handles the user interface.
-   The two applications communicate via HTTP requests. The Angular app runs on its own server (e.g., at `http://localhost:4200`) and makes API calls to the .NET backend.
-   **CORS** (Cross-Origin Resource Sharing) is configured on the backend to allow requests from the Angular app's origin.

## 2. Key Features

This project includes all the features of the React project, plus one more:
-   **User Registration and Login** with ASP.NET Core Identity.
-   **JWT-based Authentication** and **Role-based Authorization**.
-   A dedicated **Token Service** for creating JWTs.
-   **Observability with OpenTelemetry**: The project is instrumented with OpenTelemetry to generate traces for HTTP requests and database calls. This is incredibly useful for monitoring application performance and debugging issues in a distributed system.

## 3. NuGet Packages

This project introduces several packages for OpenTelemetry:

| Package                                  | Version | Purpose                                                                                                                                              |
| ---------------------------------------- | ------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| `OpenTelemetry.Extensions.Hosting`         | 1.8.1   | Provides extensions for integrating OpenTelemetry with the .NET application host.                                                                    |
| `OpenTelemetry.Instrumentation.AspNetCore` | 1.8.1   | Automatically collects telemetry data (traces) for incoming ASP.NET Core requests.                                                                   |
| `OpenTelemetry.Instrumentation.EntityFrameworkCore` | 1.0.0-beta.3 | Automatically collects telemetry data for Entity Framework Core database calls.                                                                      |
| `OpenTelemetry.Exporter.Console`         | 1.8.1   | An "exporter" that prints the collected telemetry data to the console. In a real-world scenario, you might use an exporter for Jaeger, Zipkin, or Datadog. |

It also includes the same packages as the React project for Identity and JWTs.

## 4. Database Setup

The database setup is identical to the React project. You need a **SQL Server** instance and you must update the connection string in `appsettings.json`.

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your_server_name;Database=StudentAngularDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "ThisIsASecretKeyAndItNeedsToBeLongEnoughForHmacSha256",
    "Issuer": "https://yourapp.com",
    "Audience": "https://yourapp.com"
  },
  // ...
}
```
- **`ConnectionStrings:DefaultConnection`**: Your connection string for SQL Server.
- **`Jwt`**: Your JWT configuration. **Remember to change the `Key` to a long, secret value.**

### How to Set Up the Database
Run the following command in the project's root directory:
```bash
dotnet ef database update
```

## 5. Authentication and Authorization Flow

The authentication and authorization flow using JWTs is **identical** to the one described in the `StudentProjectWIthReact` README. Please refer to that document for a detailed, step-by-step explanation of the Register -> Login -> Token Creation -> Authenticated Request -> Token Validation -> Authorization process.

## 6. Observability with OpenTelemetry

This project is configured to produce **traces**. A trace is a record of the path a request takes through your application. It's made up of one or more "spans," where each span represents a single unit of work (like an HTTP request or a database query).

### How it's Configured (`Program.cs`)

```csharp
// ...
// Define the "resource" that is generating the telemetry.
var resourceBuilder = ResourceBuilder.CreateDefault()
    .AddService(serviceName: "StudentProject.API", serviceVersion: "1.0.0");

// Add and configure OpenTelemetry.
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder => // Configure the tracing part of OpenTelemetry
    {
        tracerProviderBuilder
            .SetResourceBuilder(resourceBuilder)
            // Listen to our custom ActivitySource for custom traces.
            .AddSource(Instrumentation.ActivitySourceName)
            // Automatically create traces for incoming HTTP requests.
            .AddAspNetCoreInstrumentation(options => { options.RecordException = true; })
            // Automatically create traces for database calls.
            .AddEntityFrameworkCoreInstrumentation(options => { options.SetDbStatementForText = true; })
            // Export the traces to the console.
            .AddConsoleExporter();
    });
// ...
```

### How to See the Traces

When you run the application and make API calls (e.g., using Swagger or Postman), you will see the trace information printed in the console window.

**Example Console Output for a `GET /api/Students` request:**

You will see output that looks something like this, showing the two spans that make up the trace for this request:

1.  **HTTP Request Span**: This span represents the incoming `GET` request to the `/api/Students` endpoint. It will have a `TraceId`, a `SpanId`, and information about the HTTP method, path, and status code.
2.  **Database Query Span**: This span will be a **child** of the HTTP request span. It represents the database query that was executed by Entity Framework Core to get the list of students. It will have the same `TraceId` as the parent span. You will also see the actual SQL query text.

This parent-child relationship is what allows you to visualize the entire flow of a request and see how much time was spent in different parts of your application (e.g., how much time was spent in the database vs. in your application code). This is incredibly powerful for diagnosing performance bottlenecks.
