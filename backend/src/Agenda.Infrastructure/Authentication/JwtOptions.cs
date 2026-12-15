using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;

namespace Agenda.Infrastructure.Authentication;

public sealed record JwtOptions(
    string Issuer,
    string Audience,
    string SigningKey,
    int LifetimeMinutes)
{
    public static JwtOptions Load(IConfiguration configuration, bool isDevelopment)
    {
        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];
        var signingKey = configuration["Jwt:SigningKey"];

        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException("JWT issuer and audience must be configured.");
        }

        if (string.IsNullOrWhiteSpace(signingKey))
        {
            if (!isDevelopment)
            {
                throw new InvalidOperationException(
                    "Jwt:SigningKey must be supplied outside Development.");
            }

            signingKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        var keyBytes = Convert.FromBase64String(signingKey);
        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException("JWT signing keys must contain at least 256 bits.");
        }

        var lifetime = configuration.GetValue("Jwt:LifetimeMinutes", 60);
        if (lifetime is < 1 or > 1440)
        {
            throw new InvalidOperationException("JWT lifetime must be between 1 and 1440 minutes.");
        }

        return new JwtOptions(issuer, audience, signingKey, lifetime);
    }

    public byte[] GetSigningKeyBytes() => Convert.FromBase64String(SigningKey);
}
