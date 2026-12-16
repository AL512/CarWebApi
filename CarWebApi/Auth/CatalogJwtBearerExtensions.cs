using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CarWebApi.Auth;

public static class CatalogJwtBearerExtensions
{
    public static void AddCatalogJwtBearer(this IServiceCollection services, IConfiguration configuration)
    {
        var signingKeyText = configuration["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(signingKeyText) || Encoding.UTF8.GetByteCount(signingKeyText) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:SigningKey must come from the environment and be at least 32 bytes.");
        }

        var lifetimeText = configuration["Jwt:Lifetime"];
        if (!TimeSpan.TryParse(lifetimeText, CultureInfo.InvariantCulture, out var lifetime) || lifetime <= TimeSpan.Zero)
        {
            throw new InvalidOperationException(
                "Jwt:Lifetime must come from the environment as a positive TimeSpan.");
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKeyText));
        services.AddSingleton(new CatalogJwtOptions(signingKeyText, lifetime));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.SecurityToken is not JsonWebToken jwt || jwt.IssuedAt == DateTime.MinValue)
                        {
                            context.Fail("Token has no iat.");
                            return Task.CompletedTask;
                        }

                        var issuedAt = jwt.IssuedAt.ToUniversalTime();
                        var expires = jwt.ValidTo.ToUniversalTime();
                        if (expires - issuedAt > lifetime)
                        {
                            context.Fail("Token lifetime exceeds Jwt:Lifetime.");
                        }

                        return Task.CompletedTask;
                    }
                };
            });
    }
}
