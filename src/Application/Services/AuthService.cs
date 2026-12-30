using Core.Entities;
using Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Services;

public class AuthService
{
    private readonly IUserRepository _repository;
    private readonly IConfiguration _config;
    private readonly IPasswordHasher _hasher;

    public AuthService(IUserRepository repository, IConfiguration config, IPasswordHasher hasher)
    {
        _repository = repository;
        _config = config;
        _hasher = hasher;
    }

    public async Task<string?> Authenticate(string username, string password)
    {
        var user = await _repository.GetByUsernameAsync(username);
        if (user == null || !_hasher.Verify(password, user.PasswordHash)) return null;

        var tokenHandler = new JwtSecurityTokenHandler();

        var jwtKey = _config.GetSection("Jwt")["Key"] ?? throw new InvalidOperationException("JWT key not found");
        var key = Encoding.ASCII.GetBytes(jwtKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.Name, user.Username)
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}