using System.Net;

namespace ECommerce.IntegrationTests;

public class StartupEnvironmentTests
{
    [Fact]
    public async Task HealthCheck_InDevelopmentEnvironment_ReturnsOk()
    {
        await using var factory = CustomWebApplicationFactory.CreateForEnvironment("Development");
        using var client = factory.CreateApiClient();

        using var response = await client.GetAsync("/healthcheck");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
