using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using OrcaFacil.Core.Idioma;

namespace OrcaFacil.Tests.Idioma;

/// <summary>
/// O catálogo é um só, com três línguas: toda chave do mestre pt-BR precisa existir,
/// preenchida e com os mesmos placeholders, em inglês e em espanhol.
/// </summary>
public class CatalogoTextosTests
{
    private static readonly ResourceManager Recursos =
        new("OrcaFacil.Core.Idioma.Textos", typeof(Textos).Assembly);

    private static readonly Regex Placeholder = new(@"\{\d+\}", RegexOptions.Compiled);

    private static Dictionary<string, string> Conjunto(string cultura)
    {
        // pt-BR é o neutro (assembly principal); en e es são satélites e o teste
        // exige o satélite real (tryParents: false), sem cair no neutro em silêncio.
        var ptBr = cultura == "pt-BR";
        // Sem using: o conjunto fica no cache do ResourceManager e não pode ser descartado.
        var conjunto = Recursos.GetResourceSet(
            CultureInfo.GetCultureInfo(cultura), createIfNotExists: true, tryParents: ptBr);

        Assert.NotNull(conjunto);
        var mapa = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (DictionaryEntry entrada in conjunto)
            mapa[(string)entrada.Key] = (string)entrada.Value!;
        return mapa;
    }

    [Fact]
    public void TodaChaveDoPtBr_ExisteEmInglesEEspanhol()
    {
        var pt = Conjunto("pt-BR");
        var en = Conjunto("en");
        var es = Conjunto("es");

        Assert.NotEmpty(pt);

        foreach (var (chave, valorPt) in pt)
        {
            Assert.True(en.TryGetValue(chave, out var valorEn) && !string.IsNullOrWhiteSpace(valorEn),
                $"Chave '{chave}' ausente ou vazia no inglês.");
            Assert.True(es.TryGetValue(chave, out var valorEs) && !string.IsNullOrWhiteSpace(valorEs),
                $"Chave '{chave}' ausente ou vazia no espanhol.");
            Assert.False(string.IsNullOrWhiteSpace(valorPt), $"Chave '{chave}' vazia no pt-BR.");
        }
    }

    [Fact]
    public void InglesEEspanhol_NaoTemChaveForaDoPtBr()
    {
        var pt = Conjunto("pt-BR");
        var en = Conjunto("en");
        var es = Conjunto("es");

        Assert.Equal(pt.Keys.OrderBy(k => k, StringComparer.Ordinal),
            en.Keys.OrderBy(k => k, StringComparer.Ordinal));
        Assert.Equal(pt.Keys.OrderBy(k => k, StringComparer.Ordinal),
            es.Keys.OrderBy(k => k, StringComparer.Ordinal));
    }

    [Fact]
    public void Placeholders_CombinamNasTresLinguas()
    {
        var pt = Conjunto("pt-BR");
        var en = Conjunto("en");
        var es = Conjunto("es");

        foreach (var (chave, valorPt) in pt)
        {
            var esperado = Placeholder.Matches(valorPt).Select(m => m.Value).OrderBy(v => v, StringComparer.Ordinal);
            var ingles = Placeholder.Matches(en[chave]).Select(m => m.Value).OrderBy(v => v, StringComparer.Ordinal);
            var espanhol = Placeholder.Matches(es[chave]).Select(m => m.Value).OrderBy(v => v, StringComparer.Ordinal);

            Assert.True(esperado.SequenceEqual(ingles), $"Placeholders de '{chave}' não batem no inglês.");
            Assert.True(esperado.SequenceEqual(espanhol), $"Placeholders de '{chave}' não batem no espanhol.");
        }
    }

    [Fact]
    public void NomeDoApp_NoIdiomaDaAbertura()
    {
        Assert.Equal("Pro Orçamento", Textos.Obter("App.Nome", CultureInfo.GetCultureInfo("pt-BR")));
        Assert.Equal("Pro Budget", Textos.Obter("App.Nome", CultureInfo.GetCultureInfo("en")));
        Assert.Equal("Pro Presupuesto", Textos.Obter("App.Nome", CultureInfo.GetCultureInfo("es")));
    }

    [Fact]
    public void AbaIa_EmPt_EAIEmEnEs()
    {
        Assert.Equal("IA", Textos.Obter("Config.AbaIA", CultureInfo.GetCultureInfo("pt-BR")));
        Assert.Equal("AI", Textos.Obter("Config.AbaIA", CultureInfo.GetCultureInfo("en")));
        Assert.Equal("AI", Textos.Obter("Config.AbaIA", CultureInfo.GetCultureInfo("es")));
    }

    [Fact]
    public void TraduzirExcecao_TextoDoCatalogo_VaiParaOIdiomaDaInterface()
    {
        var culturaAnterior = Idiomas.CulturaAtual;
        try
        {
            Idiomas.Aplicar("pt-BR");
            Assert.Equal("Lançamento não encontrado.", Textos.TraduzirExcecao("Lançamento não encontrado."));

            Idiomas.Aplicar("en");
            Assert.Equal("Transaction not found.", Textos.TraduzirExcecao("Lançamento não encontrado."));

            Idiomas.Aplicar("es");
            Assert.Equal("Movimiento no encontrado.", Textos.TraduzirExcecao("Lançamento não encontrado."));
        }
        finally
        {
            Idiomas.Aplicar(culturaAnterior.Name);
        }
    }

    [Fact]
    public void TraduzirExcecao_TextoForaDoCatalogo_VoltaComoVeio()
    {
        // Mensagem com dado do usuário não se traduz.
        Assert.Equal("O produto Arroz está inativo.", Textos.TraduzirExcecao("O produto Arroz está inativo."));
        Assert.Equal(string.Empty, Textos.TraduzirExcecao(null));
    }
}
