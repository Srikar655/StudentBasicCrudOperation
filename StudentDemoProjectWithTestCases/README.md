# Student Demo Project: Unit & Integration Tests

This document provides a detailed explanation of the `StudentDemoProjectWithTestCases` project. This project contains a suite of tests for the functionality of the student management API, likely from one of the other projects in this repository (e.g., `StudentProjectWithAngular`).

## 1. Project Overview

This project is dedicated to ensuring the quality and correctness of the API. It demonstrates how to write effective unit tests for different parts of an ASP.NET Core application. The key concepts covered are:

-   **Unit Testing Controllers**: Writing tests for the API's controller actions.
-   **Unit Testing Services**: Writing tests for business logic services, like a token service.
-   **Using a Testing Framework (xUnit)**: Structuring tests using a popular framework.
-   **Using an Assertion Library (FluentAssertions)**: Writing clean, readable, and powerful assertions.
-   **Mocking Dependencies**: Isolating tests from external systems like databases and configuration files.
    -   Using an **In-Memory Database** for testing database interactions without needing a real database.
    -   Using an **In-Memory Configuration** for testing services that rely on configuration values.

## 2. Testing Framework and Libraries

This project uses a modern and powerful set of tools for testing:

| Library                               | Version | Purpose                                                                                                                                                             |
| ------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `xunit`                               | 2.9.3   | The core testing framework used to define and run tests.                                                                                                            |
| `xunit.runner.visualstudio`           | 3.1.4   | The test runner that allows you to run xUnit tests from Visual Studio's Test Explorer or the `dotnet test` command line.                                                 |
| `Microsoft.NET.Test.Sdk`              | 17.14.1 | The MSBuild SDK for .NET test projects, providing the necessary infrastructure for testing.                                                                         |
| `FluentAssertions`                    | 8.0.0   | A popular assertion library that provides a more readable and "fluent" way to write test assertions (e.g., `result.Should().Be(5);`).                                    |
| `Microsoft.EntityFrameworkCore.InMemory`| 8.0.0   | An in-memory database provider for Entity Framework Core. This is used to create a temporary, isolated database for each test run, ensuring tests are fast and reliable. |

## 3. How to Run the Tests

You can run all the tests in this project using the .NET CLI. Navigate to the root directory of this project (`StudentDemoProjectWithTestCases`) in your terminal and run the following command:

```bash
dotnet test
```

This command will discover all the tests in the project, run them, and report the results (pass, fail, or skip).

## 4. Test Files Explained

This project contains two main test files, each focusing on a different component of the application.

### `Tests/StudentControllerTest.cs`

This file contains unit tests for the `StudentsController`. The goal is to test the controller's logic in isolation from a real database.

**Key Testing Strategies:**

-   **Test Isolation**: Each test gets its own unique in-memory database. This is achieved by creating a new database with a `Guid` in the constructor of the test class. The `Dispose` method ensures the database is deleted after each test.
-   **Seeding Data**: Before each test, the in-memory database is "seeded" with a consistent set of test data. This ensures that tests run in a predictable environment.
-   **Arrange-Act-Assert Pattern**: Every test method follows this standard structure:
    1.  **Arrange**: Set up the test environment and inputs (mostly done in the constructor).
    2.  **Act**: Execute the controller action being tested.
    3.  **Assert**: Verify that the result is what you expect, using `FluentAssertions`.
-   **Test Coverage**: The tests cover all the CRUD operations in the controller:
    -   `GetStudents_ShouldReturnAllStudents`
    -   `GetStudent_WithValidId_ShouldReturnStudent`
    -   `GetStudent_WithInvalidId_ShouldReturnNotFound`
    -   `PostStudent_WithValidData_ShouldCreateStudent`
    -   `PostStudent_WithDuplicateEmail_ShouldReturnConflict`
    -   `PutStudent_WithValidData_ShouldUpdateStudent`
    -   `DeleteStudent_WithValidId_ShouldDeleteStudent`
    -   And many more tests for edge cases and invalid inputs.

### `Tests/TokenServiceTest.cs`

This file contains unit tests for the `TokenService`, which is responsible for creating JSON Web Tokens (JWTs) for authentication.

**Key Testing Strategies:**

-   **Mocking `IConfiguration`**: The `TokenService` depends on `IConfiguration` to get the JWT secret key, issuer, and audience. Instead of reading from a file, the tests create a mock `IConfiguration` object in memory. This isolates the test from the file system.
-   **Token Validation**: The tests don't just check if a token string is created. They use the `JwtSecurityTokenHandler` to decode the generated token and inspect its contents to ensure they are correct.
-   **Test Coverage**:
    -   **`CreateToken_WithValidUserAndRoles_ShouldGenerateCorrectToken`**: Verifies that a token generated for a user with roles contains the correct claims (user ID, email, roles, etc.) and properties (issuer, audience).
    -   **`CreateToken_WithUserAndNoRoles_ShouldGenerateTokenWithoutRoleClaims`**: Checks the edge case of a user without any roles and asserts that the token is still valid but correctly contains no role claims.
