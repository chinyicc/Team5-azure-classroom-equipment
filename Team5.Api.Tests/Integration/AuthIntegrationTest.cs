using System.Net;
using System.Net.Http.Json;
using Team5.Api.DTOs;
using static Team5.Api.Tests.Integration.TestHelpers;

namespace Team5.Api.Tests.Integration
{
    public class AuthIntegrationTest
    {
        [Fact]
        public async Task Login_ValidCredentials_ReturnsUserWithRole()
        {
            using var factory = new Team5ApiFactory();
            HttpClient client = factory.CreateClient();

            HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login", new { email = Admin, password = Password });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            UserDto user = await ReadAsync<UserDto>(response);
            Assert.Equal("A001", user.Id);
            Assert.Contains("Admin", user.Roles);
        }

        [Fact]
        public async Task Login_WrongPassword_Returns401()
        {
            using var factory = new Team5ApiFactory();
            HttpClient client = factory.CreateClient();

            HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login", new { email = Student, password = "wrong-password" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_FiveWrongPasswords_LocksAccountEvenForCorrectPassword()
        {
            using var factory = new Team5ApiFactory();
            HttpClient client = factory.CreateClient();

            for (int attempt = 1; attempt <= 5; attempt++)
            {
                await client.PostAsJsonAsync("/api/auth/login", new { email = Student, password = "wrong-password" });
            }

            HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login", new { email = Student, password = Password });

            Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        }

        [Fact]
        public async Task ProtectedEndpoint_WithoutLogin_Returns401NotRedirect()
        {
            using var factory = new Team5ApiFactory();
            HttpClient client = factory.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/api/resources");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AdminEndpoint_AsStudent_Returns403()
        {
            using var factory = new Team5ApiFactory();
            HttpClient student = await LoginAsync(factory, Student);

            HttpResponseMessage response = await student.PostAsJsonAsync("/api/resources",
                new { name = "Hacker Laptop", description = "Should not be created", type = "Laptop" });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}