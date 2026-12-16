using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace CarWebApi.Tests;

internal static class TestJwt
{
    public const string SigningKey = "test-only-jwt-signing-key-32bytes";

    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    public static string Create(TimeSpan? lifetime = null, string? signingKey = null)
    {
        var span = lifetime ?? TimeSpan.FromMinutes(5);
        var now = DateTime.UtcNow;
        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(signingKey ?? SigningKey));
        var token = new JwtSecurityToken(
            claims:
            [
                new Claim(
                    JwtRegisteredClaimNames.Iat,
                    EpochTime.GetIntDate(now).ToString(),
                    ClaimValueTypes.Integer64)
            ],
            notBefore: now,
            expires: now.Add(span),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
