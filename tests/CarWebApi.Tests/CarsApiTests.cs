using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CarWebApi.Tests;

[Collection(ApiCollection.Name)]
public sealed class CarsApiTests(ApiFactory factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task Create_country_brand_and_car_returns_ids()
    {
        using var client = factory.CreateClient();

        var countryId = await CreateCountry(client, "Testland");
        var brandId = await CreateBrand(client, "TestBrand", countryId);
        var carId = await CreateCar(client, "TestCar", brandId, pow: 90, length: 4000, price: 1500);

        Assert.NotEqual(Guid.Empty, countryId);
        Assert.NotEqual(Guid.Empty, brandId);
        Assert.NotEqual(Guid.Empty, carId);
    }

    [Fact]
    public async Task Get_car_returns_created_name_and_price()
    {
        using var client = factory.CreateClient();
        var brandId = await CreateBrand(client, "LookupBrand", await CreateCountry(client, "LookupLand"));
        var carId = await CreateCar(client, "LookupCar", brandId, pow: 110, length: 4200, price: 3210);

        var response = await client.GetAsync($"/api/cars/{carId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var car = await response.Content.ReadFromJsonAsync<CarDetailsResponse>(JsonOptions);
        Assert.NotNull(car);
        Assert.Equal("LookupCar", car.Name);
        Assert.Equal(3210m, car.Price);
    }

    [Fact]
    public async Task Get_unknown_car_returns_problem_details()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/cars/{Guid.NewGuid()}");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"status\":404", body);
    }

    [Fact]
    public async Task Create_car_with_empty_name_and_non_positive_price_returns_both_errors()
    {
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/cars", new
        {
            name = "",
            pow = 10,
            @long = 10,
            price = 0,
            brandId = Guid.Empty
        });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("\"propertyName\":\"Name\"", body);
        Assert.Contains("\"propertyName\":\"Price\"", body);
    }

    [Fact]
    public async Task Get_cars_filters_by_power_and_price()
    {
        using var client = factory.CreateClient();
        var band = Random.Shared.Next(100_000, 500_000);
        var brandId = await CreateBrand(client, $"FilterBrand-{band}", await CreateCountry(client, $"FilterLand-{band}"));
        var matchLow = await CreateCar(client, "MatchLow", brandId, pow: band, length: 4000, price: band);
        var matchHigh = await CreateCar(client, "MatchHigh", brandId, pow: band + 1, length: 4000, price: band + 1);
        await CreateCar(client, "TooExpensive", brandId, pow: band + 2, length: 4000, price: band + 100_000);

        var response = await client.GetAsync($"/api/cars?minPower={band}&maxPrice={band + 10}&pageSize=20");
        var page = await response.Content.ReadFromJsonAsync<CarPageResponse>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(page);
        Assert.Equal(2, page.TotalCount);
        Assert.Equal(
            new[] { matchLow, matchHigh }.Order(),
            page.Items.Select(item => item.Id).Order());
    }

    [Fact]
    public async Task Get_cars_page_size_limits_items()
    {
        using var client = factory.CreateClient();
        var brandId = await CreateBrand(client, "PageBrand", await CreateCountry(client, "PageLand"));
        await CreateCar(client, "PageOne", brandId, pow: 80, length: 4000, price: 1000);
        await CreateCar(client, "PageTwo", brandId, pow: 81, length: 4000, price: 1100);
        await CreateCar(client, "PageThree", brandId, pow: 82, length: 4000, price: 1200);

        var response = await client.GetAsync("/api/cars?pageSize=1");
        var page = await response.Content.ReadFromJsonAsync<CarPageResponse>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(page);
        Assert.Single(page.Items);
        Assert.True(page.TotalCount > 1);
    }

    [Fact]
    public async Task Delete_car_then_get_returns_not_found()
    {
        using var client = factory.CreateClient();
        var brandId = await CreateBrand(client, "DeleteBrand", await CreateCountry(client, "DeleteLand"));
        var carId = await CreateCar(client, "DeleteCar", brandId, pow: 95, length: 4000, price: 1600);

        var deleted = await client.DeleteAsync($"/api/cars/{carId}");
        var loaded = await client.GetAsync($"/api/cars/{carId}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, loaded.StatusCode);
        Assert.Equal("application/problem+json", loaded.Content.Headers.ContentType?.MediaType);
    }

    private static async Task<Guid> CreateCountry(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/countries", new { name });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await ReadId(response);
    }

    private static async Task<Guid> CreateBrand(HttpClient client, string name, Guid countryId)
    {
        var response = await client.PostAsJsonAsync("/api/brands", new { name, countryId });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await ReadId(response);
    }

    private static async Task<Guid> CreateCar(
        HttpClient client,
        string name,
        Guid brandId,
        int pow,
        int length,
        decimal price)
    {
        var response = await client.PostAsJsonAsync("/api/cars", new
        {
            name,
            pow,
            @long = length,
            price,
            brandId
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await ReadId(response);
    }

    private static async Task<Guid> ReadId(HttpResponseMessage response)
    {
        var id = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        return id;
    }

    private sealed record CarDetailsResponse(string Name, decimal Price);

    private sealed record CarPageResponse(List<CarItemResponse> Items, int TotalCount);

    private sealed record CarItemResponse(Guid Id);
}
