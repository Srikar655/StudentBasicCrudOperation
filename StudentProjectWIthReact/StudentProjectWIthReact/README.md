# Student Project with React: API with JWT Authentication

This document provides a detailed explanation of the `StudentProjectWIthReact` project. This is a sophisticated ASP.NET Core Web API that includes a complete authentication and authorization system using JSON Web Tokens (JWTs). It's designed to serve as a backend for a modern frontend application, such as one built with React.

## 1. Project Architecture

This project is designed as a **decoupled backend**. This means:
-   The **ASP.NET Core API** is responsible for business logic, data storage, and authentication.
-   The **React Frontend** (which is not included in this project, but is expected to run separately) is responsible for the user interface.
-   The two applications communicate via HTTP requests. The React app runs on its own server (e.g., at `http://localhost:3000`) and makes API calls to the .NET backend (e.g., at `https://localhost:7123`).
-   **CORS** (Cross-Origin Resource Sharing) is configured on the backend to allow requests from the React app's origin.

## 2. Key Features

-   **User Registration and Login**: Endpoints for creating new users and logging in.
-   **ASP.NET Core Identity**: Uses the robust and secure Identity framework to manage users and roles.
-   **JWT-based Authentication**: Issues JWTs upon successful login. These tokens are then used to authenticate subsequent requests.
-   **Role-based Authorization**: Endpoints can be restricted to users with specific roles (e.g., "Admin" or "User").
-   **Token Service**: A dedicated service for creating JWTs.
-   **SQL Server Database**: This project is configured to use Microsoft SQL Server for data storage.

## 3. NuGet Packages

This project introduces several important packages for identity and authentication:

| Package                                  | Version | Purpose                                                                                                                                     |
| ---------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------- |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 8.0.0   | Provides the Entity Framework Core implementation of ASP.NET Core Identity, allowing you to store user information in a database. |
| `Microsoft.AspNetCore.Authentication.JwtBearer`     | 8.0.0   | Provides middleware for validating JWTs sent by the client.                                                                         |
| `Microsoft.EntityFrameworkCore.SqlServer`           | 8.0.0   | The database provider that allows Entity Framework Core to connect to a Microsoft SQL Server database.                              |

## 4. Database Setup

This project uses **ASP.NET Core Identity**, which creates several tables in the database to store user information (`AspNetUsers`), roles (`AspNetRoles`), user roles (`AspNetUserRoles`), etc.

### `appsettings.json`

You need to update the connection string in `appsettings.json` to point to your SQL Server instance.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your_server_name;Database=StudentReactDB;Trusted_Connection=True;TrustServerCertificate=True;"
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
- **`Jwt`**: This section contains the configuration for creating JWTs. **You must change the `Key` to a long, secret value.**

### How to Set Up the Database

1.  **Install SQL Server**: If you don't have it, you can install the free [SQL Server Developer Edition](https://www.microsoft.com/en-us/sql-server/sql-server-downloads).
2.  **Apply Migrations**: This project has migrations for both the `Student` entity and the Identity tables. To create the database and all the necessary tables, run the following command in the project's root directory:
    ```bash
    dotnet ef database update
    ```

## 5. Authentication and Authorization Flow

This is a step-by-step guide to how authentication works in this application.

### Step 1: User Registration

1.  A user on the React frontend fills out a registration form.
2.  The frontend sends a `POST` request to `/api/auth/register` with the user's details (`username`, `email`, `password`).
3.  The `AuthController`'s `Register` method is called.
4.  It uses the `UserManager` service to create a new `ApplicationUser` and save it to the database. The password is automatically hashed.
5.  A default role of "User" is assigned to the new user.

### Step 2: User Login

1.  The user sends their `username` and `password` to the `/api/auth/login` endpoint.
2.  The `AuthController`'s `Login` method uses `UserManager.CheckPasswordAsync()` to securely verify the credentials.
3.  If the credentials are correct, it calls the `ITokenService` to create a JWT.

### Step 3: Token Creation (`TokenService`)

1.  The `TokenService` creates a list of "claims" for the user. A claim is a statement about the user, such as their ID, username, email, and roles.
2.  It reads the `Key`, `Issuer`, and `Audience` from `appsettings.json`.
3.  It creates a `SymmetricSecurityKey` with the secret key and uses it to create `SigningCredentials`. This signature proves that the token was issued by your server and has not been tampered with.
4.  It creates the token with the claims, an expiration date, and the signing credentials.
5.  It returns the token as a string to the `AuthController`.
6.  The `AuthController` sends the token back to the React client.

### Step 4: Making Authenticated Requests

1.  The React client stores the received JWT (e.g., in local storage or memory).
2.  For any subsequent request to a protected API endpoint, the client must include the token in the `Authorization` header with the "Bearer" scheme.
    ```
    Authorization: Bearer <your_jwt_here>
    ```
3.  The `.NET` backend receives the request. The **JWT Bearer Middleware** (`app.UseAuthentication()`) automatically inspects the `Authorization` header.

### Step 5: Token Validation

1.  The JWT Bearer Middleware validates the token:
    -   Is the signature valid (i.e., was it signed with our secret key)?
    -   Has the token expired?
    -   Is the issuer correct?
    -   Is the audience correct?
2.  If the token is valid, the middleware decodes its claims and creates a `ClaimsPrincipal` object representing the authenticated user. This object is attached to the `HttpContext.User`.

### Step 6: Authorization

1.  The request proceeds to the **Authorization Middleware** (`app.UseAuthorization()`).
2.  This middleware checks the `[Authorize]` attributes on the controller action.
    -   If there's just `[Authorize]`, it only checks if the user is authenticated.
    -   If there's `[Authorize(Roles = "Admin")]`, it checks if the user is authenticated AND has an "Admin" role claim.
3.  If the user is authorized, the controller action is executed. If not, a `403 Forbidden` (or `401 Unauthorized`) response is sent.

## 6. Code Explanation

### `Program.cs` (Authentication Setup)

```csharp
// ...
// 1. Add ASP.NET Core Identity services
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// 2. Configure Authentication and JWT Bearer
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Configure how to validate the token
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = configuration["Jwt:Audience"],
        ValidIssuer = configuration["Jwt:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
    };
});

// 3. Register our custom token service
builder.Services.AddScoped<ITokenService, TokenService>();

// ...
var app = builder.Build();
// ...

// 4. Add the authentication and authorization middleware to the pipeline
// IMPORTANT: UseAuthentication must come before UseAuthorization.
app.UseAuthentication();
app.UseAuthorization();

// ...
```

### `Controllers/AuthController.cs`

This controller handles the login and registration process.

```csharp
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    // ... (Constructor)

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await _userManager.FindByNameAsync(loginDto.Username);

        if (user != null && await _userManager.CheckPasswordAsync(user, loginDto.Password))
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            // Create the token if credentials are valid
            var token = _tokenService.CreateToken(user, userRoles);
            return Ok(new LoginResponseDto(token));
        }

        return Unauthorized(new { message = "Invalid credentials" });
    }

    // This endpoint requires a valid JWT.
    [HttpGet("protected-data")]
    [Authorize]
    public IActionResult GetProtectedData()
    {
        // The User object is populated by the authentication middleware.
        return Ok($"Hello {User.Identity?.Name}, you are authenticated.");
    }

    // This endpoint requires a valid JWT AND the user to be in the "Admin" role.
    // NOTE: The original code had a typo here (Roles = "User"). It should be "Admin"
    // to match the method name's intent.
    [HttpGet("admin-data")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminData()
    {
        return Ok($"Hello {User.Identity?.Name}, you are an Admin.");
    }
}
```
