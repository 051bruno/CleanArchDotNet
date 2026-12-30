using System.IdentityModel.Tokens.Jwt;
using Application.Services;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Moq;

namespace UnitTests;

public class AuthServiceTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    private AuthService CriarServico()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.GetByUsernameAsync("teste"))
            .ReturnsAsync(new User("teste", _hasher.Hash("senha-correta")));

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "chave-de-teste-com-mais-de-32-caracteres"
            })
            .Build();

        return new AuthService(repo.Object, config, _hasher);
    }

    [Fact]
    public async Task Deve_gerar_token_com_o_nome_do_usuario_quando_a_senha_esta_correta()
    {
        var token = await CriarServico().Authenticate("teste", "senha-correta");

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Contains(jwt.Claims, c => c.Value == "teste");
    }

    [Fact]
    public async Task Nao_deve_gerar_token_quando_a_senha_esta_errada() =>
        Assert.Null(await CriarServico().Authenticate("teste", "senha-errada"));

    [Fact]
    public async Task Nao_deve_gerar_token_quando_o_usuario_nao_existe() =>
        Assert.Null(await CriarServico().Authenticate("desconhecido", "senha-correta"));
}
