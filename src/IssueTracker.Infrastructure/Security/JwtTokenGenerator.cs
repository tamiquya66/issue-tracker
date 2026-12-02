using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using IssueTracker.Application.Services;
using IssueTracker.Domain.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace IssueTracker.Infrastructure.Security;

public sealed class JwtTokenGenerator(
    IOptions<JwtOptions> jwtOptions,
    IDateTimeProvider dateTimeProvider) : IJwtTokenGenerator
{
    public string Generate(User user)
    {
        var options = jwtOptions.Value;
        var now = dateTimeProvider.UtcNow;

        var claims = new[]
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                user.Id.Value.ToString()),
/*
            new Claim(
                "role",
                user.Role.Value),
*/
            new Claim(
                "session",
                Convert.ToHexString(
                    RandomNumberGenerator.GetBytes(16)))
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: now.AddMinutes(
                options.LifetimeMinutes).UtcDateTime,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}