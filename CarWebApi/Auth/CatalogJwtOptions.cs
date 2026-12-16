namespace CarWebApi.Auth;

public sealed record CatalogJwtOptions(string SigningKey, TimeSpan Lifetime);
