using Teste.LojaApi.Api;
using Xunit;

namespace Teste.LojaApi.UnitTests;

public class SaudacaoTests
{
    [Fact]
    public void SaudaPeloNome() => Assert.Equal("Olá, time!", Saudacao.Para(" time "));

    [Fact]
    public void SemNomeUsaPadrao() => Assert.Equal("Olá, visitante!", Saudacao.Para(null));

    [Fact]
    public void SoEspacosUsaPadrao() => Assert.Equal("Olá, visitante!", Saudacao.Para("   "));
}
