using System.Globalization;
using OrcaFacil.Core.Idioma;
using OrcaFacil.Core.Planilha;

namespace OrcaFacil.Tests.Idioma;

public class MoedasTests
{
    [Theory]
    [InlineData("R$", "R$")]
    [InlineData("$", "$")]
    [InlineData("€", "€")]
    [InlineData("  £  ", "£")]
    [InlineData("US$", "US$")]
    [InlineData("", "R$")]
    [InlineData(null, "R$")]
    [InlineData("   ", "R$")]
    [InlineData("MUITO$", "R$")]
    [InlineData("R$1", "R$")]
    [InlineData("R$.", "R$")]
    [InlineData("R$,", "R$")]
    public void Normalizar_AceitaSimboloCurtoERecusaOResto(string? entrada, string esperado)
    {
        Assert.Equal(esperado, Moedas.Normalizar(entrada));
    }

    [Fact]
    public void Principais_SaoAsTresNaOrdemDosBotoes()
    {
        Assert.Equal(["R$", "$", "€"], Moedas.Principais.Select(opcao => opcao.Simbolo).ToArray());
        Assert.True(Moedas.EhPrincipal("$"));
        Assert.False(Moedas.EhPrincipal("£"));
    }

    [Fact]
    public void DefinirSimbolo_MudaSoOSimbolo_EValeNaHoraParaToStringC()
    {
        var simboloAnterior = CulturaMoeda.Simbolo;
        var culturaAnterior = CultureInfo.CurrentCulture;
        try
        {
            CulturaMoeda.DefinirSimbolo("$");
            CultureInfo.CurrentCulture = CulturaMoeda.Atual;

            Assert.Equal("$", CulturaMoeda.Simbolo);
            Assert.Equal("$ 1.234,56", 1234.56m.ToString("C"));
            // O formato do número não muda: separadores continuam pt-BR.
            Assert.Equal("1.234,56", 1234.56m.ToString("N2"));
            // A cultura somente leitura usada na leitura de valores não herda o símbolo.
            Assert.Equal("R$", CulturaMoeda.PtBr.NumberFormat.CurrencySymbol);
        }
        finally
        {
            CulturaMoeda.DefinirSimbolo(simboloAnterior);
            CultureInfo.CurrentCulture = culturaAnterior;
        }
    }

    [Fact]
    public void FormatoMoedaDaPlanilha_UsaOSimboloAtual()
    {
        var simboloAnterior = CulturaMoeda.Simbolo;
        try
        {
            CulturaMoeda.DefinirSimbolo("€");
            Assert.Equal("\"€\" #,##0.00", PlanilhaPtBr.FormatoMoeda);
        }
        finally
        {
            CulturaMoeda.DefinirSimbolo(simboloAnterior);
        }
    }
}
