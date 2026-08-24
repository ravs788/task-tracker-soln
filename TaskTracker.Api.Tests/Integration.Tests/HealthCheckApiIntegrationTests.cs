using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskTracker.Api.DTOs;

namespace TaskTracker.Api.Tests.Integration.Tests
{
    public class HealthCheckApiIntegrationTests : IClassFixture<TaskApiTestFactory>
    {
        private readonly HttpClient _client;

        public HealthCheckApiIntegrationTests(TaskApiTestFactory factory)
        {
            _client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });
        }

        [Fact]
        public async Task Get_ReturnsOk()
        {
            var response = await _client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<HealthResponse>();

            Assert.NotNull(content);
            Assert.Equal("Healthy", content.Status);
            Assert.True(content.Checks.TryGetValue("database", out var database));
            Assert.Equal("Healthy", database.Status);
        }
    }
}
