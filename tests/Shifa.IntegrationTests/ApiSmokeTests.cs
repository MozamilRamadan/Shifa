
using System.Net;
using Shifa.IntegrationTests.Infrastructure;

namespace Shifa.IntegrationTests;

public class ApiSmokeTests : IClassFixture<ShifaApiFactory>
{
    private readonly HttpClient _client;

    public ApiSmokeTests(ShifaApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task SwaggerEndpoint_ShouldReturnSuccess()
    {
        var response = await _client.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
