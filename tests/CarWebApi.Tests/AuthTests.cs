using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CarWebApi.Tests;

[Collection(ApiCollection.Name)]
public sealed class AuthTests(ApiFactory factory)
{
    [Theory]
    [InlineData("/api/cars")]
    [InlineData("/api/brands")]
    [InlineData("/api/countries")]
    public async Task Get_without_token_returns_unauthorized(string path)
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = null;

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_country_without_token_returns_unauthorized()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = null;

        var response = await client.PostAsJsonAsync("/api/countries", new { name = "NoToken" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_cars_with_wrong_signature_returns_unauthorized()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestJwt.Create(signingKey: "another-jwt-signing-key-32-bytes!"));

        var response = await client.GetAsync("/api/cars");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_cars_with_lifetime_over_the_limit_returns_unauthorized()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestJwt.Create(lifetime: TestJwt.Lifetime + TimeSpan.FromMinutes(1)));

        var response = await client.GetAsync("/api/cars");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task Health_without_token_returns_ok(string path)
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = null;

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}