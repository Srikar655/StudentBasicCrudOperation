# Student Demo Project: Pagination & Sorting

This document provides a detailed explanation of the `StudentDemoProjectPagination&Sorting` project. It enhances the basic CRUD API by adding server-side pagination and sorting to the endpoint that retrieves a list of students.

## 1. Project Overview

This project demonstrates how to efficiently handle large datasets in a web API by implementing pagination and sorting. The key concepts covered are:

-   **Server-Side Pagination**: Instead of sending all the data at once, the server sends a small, manageable "page" of data.
-   **Server-Side Sorting**: The client can request the data to be sorted by a specific column in either ascending or descending order.
-   **Using `IQueryable`**: This project uses `IQueryable` to build database queries dynamically, which is crucial for performance when implementing pagination and sorting.

## 2. .NET Version

This project is built using **.NET 8.0**.

### How to Install .NET 8.0

You can download the .NET 8.0 SDK from the official website:

[https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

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

```bash
dotnet restore
```

## 4. Database Configuration

The database configuration is the same as in the previous projects. You need a MySQL database and an updated connection string in `appsettings.json`.

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=studentdb_pagination;user=root;password=password"
  },
  // ...
}
```

### How to Set Up the Database

1.  **Install MySQL**.
2.  **Create a new database** (e.g., `studentdb_pagination`).
3.  **Apply Migrations**:

    ```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```

## 5. API Endpoints

This project includes a new endpoint for querying students with pagination and sorting:

| Method | URL                   | Description                                             |
| ------ | --------------------- | ------------------------------------------------------- |
| `GET`  | `/api/Students/query` | Get a paginated and sorted list of students.            |

## 6. Code Explanation

This section focuses on the implementation of pagination and sorting.

### `DTOS/PagedResult.cs`

This file defines a generic record to structure the paginated response.

```csharp
namespace StudentDemoProjectPagination_Sorting.DTOS
{
    // A generic record to hold paginated data and its metadata.
    public record PagedResult<T>
    (
        // The list of items for the current page.
        List<T> Items,
        // The current page number.
        int PageNumber,
        // The number of items per page.
        int PageSize,
        // The total number of items across all pages.
        int TotalCount
    )
    {
        // A calculated property to determine the total number of pages.
        // It divides the total count by the page size and rounds up to the nearest integer.
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
```

### `Controllers/StudentsController.cs`

The controller contains the new `GetStudentsWithQuery` action.

```csharp
// ... (usings and class definition)

// GET: api/Students/query
// This action provides server-side pagination and sorting.
[HttpGet("query")]
public async Task<ActionResult<PagedResult<StudentDto>>> GetStudentsWithQuery(
    // [FromQuery] binds these parameters from the URL query string.
    // Default values are provided for each parameter.
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? sortColumn = "FirstName",
    [FromQuery] string? sortOrder = "asc")
{
    // Start with IQueryable to build the query dynamically.
    // IQueryable allows EF Core to translate the entire query (including sorting
    // and pagination) into a single SQL statement, which is very efficient.
    IQueryable<Student> query = _context.Students.AsQueryable();

    // Apply Sorting
    // Check if the sort order is descending.
    if (string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase))
    {
        // Apply OrderByDescending based on the sort column.
        if (string.Equals(sortColumn, "LastName", StringComparison.OrdinalIgnoreCase))
            query = query.OrderByDescending(s => s.LastName);
        else if (string.Equals(sortColumn, "Email", StringComparison.OrdinalIgnoreCase))
            query = query.OrderByDescending(s => s.Email);
        else // Default sort column is FirstName.
            query = query.OrderByDescending(s => s.FirstName);
    }
    else // Default to ascending order.
    {
        // Apply OrderBy based on the sort column.
        if (string.Equals(sortColumn, "LastName", StringComparison.OrdinalIgnoreCase))
            query = query.OrderBy(s => s.LastName);
        else if (string.Equals(sortColumn, "Email", StringComparison.OrdinalIgnoreCase))
            query = query.OrderBy(s => s.Email);
        else // Default sort column is FirstName.
            query = query.OrderBy(s => s.FirstName);
    }

    // Get the total count before applying pagination. This is important for the
    // pagination metadata.
    var totalCount = await query.CountAsync();

    // Apply Pagination
    // The Skip() method skips a specified number of elements in a sequence.
    // The Take() method returns a specified number of contiguous elements from the start.
    var pagedStudents = await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    // Map the final list of entities to our StudentDto record.
    var studentDtos = pagedStudents.Select(student => ToStudentDto(student)).ToList();

    // Create the paginated result using our PagedResult record.
    var result = new PagedResult<StudentDto>(studentDtos, pageNumber, pageSize, totalCount);

    // Return the paginated result with a 200 OK status.
    return Ok(result);
}
```

## 7. Concepts: Pagination and Sorting

### Why are Pagination and Sorting Important?

When you have a large number of records in your database, retrieving all of them at once can be slow and inefficient. It can cause:

-   **High memory usage** on the server.
-   **Slow response times** for the client.
-   **Poor user experience** in the client application.

**Pagination** solves this by breaking the data into smaller chunks (pages). The client can then request one page at a time.

**Sorting** allows the client to control the order in which the data is presented, which is a common requirement for user interfaces.

### How to Use the Pagination and Sorting Endpoint

You can control the pagination and sorting by providing query parameters in the URL. Here are some examples:

-   **Get the first page of 10 students, sorted by `FirstName` (default behavior):**
    `/api/Students/query`

-   **Get the third page of 5 students:**
    `/api/Students/query?pageNumber=3&pageSize=5`

-   **Get students sorted by `LastName` in descending order:**
    `/api/Students/query?sortColumn=LastName&sortOrder=desc`

-   **Combine pagination and sorting:**
    `/api/Students/query?pageNumber=2&pageSize=20&sortColumn=Email&sortOrder=asc`
