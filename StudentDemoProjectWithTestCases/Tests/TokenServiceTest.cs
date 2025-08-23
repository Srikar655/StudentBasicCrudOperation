namespace StudentDemoProjectWithTestCases.Tests
{
    // In your test project
    using FluentAssertions;
    using Microsoft.Extensions.Configuration;
    using StudentProjectWithAngular.Models; // Or wherever ApplicationUser and ITokenService live
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Security.Claims;
    using Xunit;

    public class TokenServiceTest
    {
        private readonly IConfiguration _mockConfiguration;
        private readonly TokenService _tokenService;

        public TokenServiceTest()
        {
            // 1. Arrange: Mock IConfiguration with an in-memory dictionary
            var jwtSettings = new Dictionary<string, string>
            {
                {"Jwt:Key", "ThisIsMySuperSecretKeyForTesting123!"}, // Must be long enough for HMACSHA256
                {"Jwt:Issuer", "https://test.issuer.com"},
                {"Jwt:Audience", "https://test.audience.com"}
            };

            _mockConfiguration = new ConfigurationBuilder()
                .AddInMemoryCollection(jwtSettings)
                .Build();

            // 2. Arrange: Instantiate the service with the mocked configuration
            _tokenService = new TokenService(_mockConfiguration);
        }

        [Fact]
        public void CreateToken_WithValidUserAndRoles_ShouldGenerateCorrectToken()
        {
            // Arrange
            var testUser = new ApplicationUser
            {
                Id = "user-guid-123",
                UserName = "testuser",
                Email = "test@example.com"
            };
            var testRoles = new List<string> { "User", "Admin" };

            // Act
            string tokenString = _tokenService.CreateToken(testUser, testRoles);

            // Assert
            // A. Basic validation
            tokenString.Should().NotBeNullOrWhiteSpace();

            // B. Decode the token to verify its contents
            var handler = new JwtSecurityTokenHandler();
            var decodedToken = handler.ReadJwtToken(tokenString);

            // C. Verify the claims
            decodedToken.Claims.Should().ContainSingle(c => c.Type == JwtRegisteredClaimNames.NameId && c.Value == testUser.Id);
            decodedToken.Claims.Should().ContainSingle(c => c.Type == JwtRegisteredClaimNames.Name && c.Value == testUser.UserName);
            decodedToken.Claims.Should().ContainSingle(c => c.Type == JwtRegisteredClaimNames.Email && c.Value == testUser.Email);

            // D. Verify the role claims
            var roleClaims = decodedToken.Claims.Where(c => c.Type == "role").ToList();
            roleClaims.Should().HaveCount(2);
            roleClaims.Should().Contain(c => c.Value == "User");
            roleClaims.Should().Contain(c => c.Value == "Admin");

            // E. Verify the token properties from configuration
            decodedToken.Issuer.Should().Be("https://test.issuer.com");
            decodedToken.Audiences.Should().Contain("https://test.audience.com");
        }

        [Fact]
        public void CreateToken_WithUserAndNoRoles_ShouldGenerateTokenWithoutRoleClaims()
        {
            // Arrange
            var testUser = new ApplicationUser
            {
                Id = "user-guid-456",
                UserName = "noroleuser",
                Email = "norole@example.com"
            };
            var emptyRoles = new List<string>(); // No roles

            // Act
            string tokenString = _tokenService.CreateToken(testUser, emptyRoles);

            // Assert
            var handler = new JwtSecurityTokenHandler();
            var decodedToken = handler.ReadJwtToken(tokenString);

            // Verify that there are NO role claims
            decodedToken.Claims.Should().NotContain(c => c.Type == ClaimTypes.Role);

            // Verify other claims are still present
            decodedToken.Claims.Should().ContainSingle(c => c.Type == JwtRegisteredClaimNames.NameId && c.Value == testUser.Id);
        }
    }
}
