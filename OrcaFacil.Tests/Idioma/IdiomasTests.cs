using System.Globalization;
using OrcaFacil.Core.Idioma;
using OrcaFacil.Tests.Tema;

namespace OrcaFacil.Tests.Idioma;

public class IdiomasTests
{
    [Theory]
    [InlineData("pt-BR", true)]
    [InlineData("en", true)]
    [InlineData("es", true)]
    [InlineData("fr", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void EhSuportado_SoOsTresIdiomas(string? codigo, bool esperado)
    {
        Assert.Equal(esperado, Idiomas.EhSuportado(codigo));
    }

    [Fact]
    public void ResolverInicial_PreferenciaGravadaGanha()
    {
        Assert.Equal("es", Idiomas.ResolverInicial("es", CultureInfo.GetCultureInfo("en")));
        Assert.Equal("pt-BR", Idiomas.ResolverInicial("pt-BR", CultureInfo.GetCultureInfo("es")));
    }

    [Fact]
    public void ResolverInicial_SemPreferencia_UsaOAparelhoQuandoSuportado()
    {
        Assert.Equal("en", Idiomas.ResolverInicial("", CultureInfo.GetCultureInfo("en")));
        Assert.Equal("es", Idiomas.ResolverInicial("", CultureInfo.GetCultureInfo("es-MX")));
        Assert.Equal("pt-BR", Idiomas.ResolverInicial("", CultureInfo.GetCultureInfo("pt-BR")));
    }

    [Fact]
    public void ResolverInicial_PreferenciaInvalida_CaiNoAparelhoOuPtBr()
    {
        Assert.Equal("en", Idiomas.ResolverInicial("fr", CultureInfo.GetCultureInfo("en")));
        Assert.Equal("pt-BR", Idiomas.ResolverInicial("fr", CultureInfo.GetCultureInfo("fr-FR")));
    }

    [Fact]
    public void ResolverInicial_AparelhoForaDosTres_PtBr()
    {
        Assert.Equal("pt-BR", Idiomas.ResolverInicial("", CultureInfo.GetCultureInfo("fr-FR")));
        Assert.Equal("pt-BR", Idiomas.ResolverInicial("", CultureInfo.GetCultureInfo("de-DE")));
    }

    [Fact]
    public void Aplicar_MudaApenasACulturaDeInterface()
    {
        var culturaAtualAnterior = Idiomas.CulturaAtual;
        var culturaAnterior = CultureInfo.CurrentUICulture;
        var padraoAnterior = CultureInfo.DefaultThreadCurrentUICulture;
        try
        {
            Idiomas.Aplicar("en");
            Assert.Equal("en", Idiomas.CulturaAtual.Name);
            Assert.Equal("en", CultureInfo.CurrentUICulture.Name);

            // Moeda e números nunca mudam: a cultura de formatação continua pt-BR.
            Assert.Equal("pt-BR", CultureInfo.CurrentCulture.Name);
        }
        finally
        {
            Idiomas.Aplicar(culturaAtualAnterior.Name);
            CultureInfo.CurrentUICulture = culturaAnterior;
            CultureInfo.DefaultThreadCurrentUICulture = padraoAnterior;
        }
    }

    [Fact]
    public void Obter_SegueCulturaAtual_MesmoComThreadEmOutraCultura()
    {
        // No app cada callback do WebView roda na cultura do dispatcher (a do aparelho),
        // então o catálogo tem de ler Idiomas.CulturaAtual, não a cultura da thread.
        var culturaAtualAnterior = Idiomas.CulturaAtual;
        var culturaAnterior = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
            Idiomas.Aplicar("pt-BR");
            Assert.Equal("Orçamento Mensal", Textos.Obter("Menu.Orcamento"));

            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("pt-BR");
            Idiomas.Aplicar("en");
            Assert.Equal("Monthly Budget", Textos.Obter("Menu.Orcamento"));
        }
        finally
        {
            Idiomas.Aplicar(culturaAtualAnterior.Name);
            CultureInfo.CurrentUICulture = culturaAnterior;
        }
    }

    [Fact]
    public void PreferenciaGravada_EstaNaChaveDoIdioma()
    {
        // Espelha o que o serviço do app faz: grava em Config.Idioma e a abertura lê daí.
        var memoria = new PreferenciasEmMemoria();
        memoria.Definir(Idiomas.ChavePreferencia, "en");

        var resolvido = Idiomas.ResolverInicial(
            memoria.Obter(Idiomas.ChavePreferencia, ""),
            CultureInfo.GetCultureInfo("pt-BR"));

        Assert.Equal("Config.Idioma", Idiomas.ChavePreferencia);
        Assert.Equal("en", resolvido);
    }
}
