using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CarWebApi.Tests;

[Collection(ApiCollection.Name)]
public sealed class DemoTokenTests(ApiFactory factory)
{
    [Fact]
    public async Task Testing_does_not_expose_demo_token()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = null;

        var response = await client.GetAsync("/auth/token");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Development_token_authorizes_catalog_get()
    {
        await using var development = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
        });
        using var issuer = development.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var issued = await issuer.GetAsync("/auth/token");
        var token = (await issued.Content.ReadAsStringAsync()).Trim();

        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(token));

        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var cars = await client.GetAsync("/api/cars");

        Assert.Equal(HttpStatusCode.OK, cars.StatusCode);
    }
}
