
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Shifa.IntegrationTests.Infrastructure;

public sealed class ShifaApiFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "SHIFA_TEST_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "SHIFA_TEST_CONNECTION_STRING is not configured.");
        }

        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = connectionString,

                    ["Jwt:SecretKey"] = new string('T', 64),
                    ["Jwt:Issuer"] = "Shifa.IntegrationTests",
                    ["Jwt:Audience"] = "Shifa.IntegrationTests",

                    ["AdminSeed:Email"] = "integration.admin@shifa.local",
                    ["AdminSeed:Password"] = "TestAdmin123",
                    ["AdminSeed:FirstName"] = "Integration",
                    ["AdminSeed:LastName"] = "Admin",

                    ["Cloudinary:CloudName"] = "integration-tests",
                    ["Cloudinary:ApiKey"] = "integration-tests",
                    ["Cloudinary:ApiSecret"] = "integration-tests"
                });
        });

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}
