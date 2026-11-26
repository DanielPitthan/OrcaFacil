using OrcaFacil.Core.Data;
using OrcaFacil.Core.Idioma;
using OrcaFacil.Tests.Tema;

namespace OrcaFacil.Tests.Idioma;

public class AberturaInicialTests
{
    [Fact]
    public void SemMarca_NaoEstaConfigurada_EAssistenteApareceQuandoPronta()
    {
        var memoria = new PreferenciasEmMemoria();

        Assert.False(AberturaInicial.EstaConfigurada(memoria));
        Assert.True(AberturaInicial.DeveMostrarAssistente(FaseInicializacao.Pronta, memoria));
    }

    [Fact]
    public void ComMarca_AssistenteNaoAparece()
    {
        var memoria = new PreferenciasEmMemoria();
        AberturaInicial.MarcarConfigurada(memoria);

        Assert.True(AberturaInicial.EstaConfigurada(memoria));
        Assert.False(AberturaInicial.DeveMostrarAssistente(FaseInicializacao.Pronta, memoria));
    }

    [Theory]
    [InlineData(FaseInicializacao.Pendente)]
    [InlineData(FaseInicializacao.EmAndamento)]
    [InlineData(FaseInicializacao.Falhou)]
    public void FaseNaoPronta_AssistenteNaoAparece(FaseInicializacao fase)
    {
        var memoria = new PreferenciasEmMemoria();

        Assert.False(AberturaInicial.DeveMostrarAssistente(fase, memoria));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fr")]
    public void PularSemIdioma_NaoConclui(string? idioma)
    {
        // O idioma é obrigatório: sem escolha nem Continuar nem Pular fecham o assistente.
        Assert.False(AberturaInicial.PodeConcluir(idioma));
    }

    [Theory]
    [InlineData("pt-BR")]
    [InlineData("en")]
    [InlineData("es")]
    public void ComIdiomaEscolhido_Conclui(string idioma)
    {
        Assert.True(AberturaInicial.PodeConcluir(idioma));
    }
}
