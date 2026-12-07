using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace WorkStudyOS.IntegrationTests;

/// <summary>
/// API integration tests using WebApplicationFactory.
/// NOTE: these need a MySQL database (or Testcontainers) to run.
/// See docs/SETUP.md. The health check itself does not touch the DB.
/// </summary>
public sealed class HealthCheckTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthCheckTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
