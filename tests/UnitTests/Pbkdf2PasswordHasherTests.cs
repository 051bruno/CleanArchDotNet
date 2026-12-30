using Infrastructure.Security;

namespace UnitTests;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Nao_deve_guardar_a_senha_em_texto_puro() =>
        Assert.DoesNotContain("segredo", _hasher.Hash("segredo"));

    [Fact]
    public void Deve_gerar_hashes_diferentes_para_a_mesma_senha() =>
        Assert.NotEqual(_hasher.Hash("segredo"), _hasher.Hash("segredo"));

    [Theory]
    [InlineData("segredo", true)]
    [InlineData("Segredo", false)]
    public void Deve_validar_a_senha(string tentativa, bool esperado) =>
        Assert.Equal(esperado, _hasher.Verify(tentativa, _hasher.Hash("segredo")));
}
