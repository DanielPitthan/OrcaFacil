using System.Globalization;
using OrcaFacil.Core.Idioma;
using OrcaFacil.Core.Tutorial;
using OrcaFacil.Tests.Tema;

namespace OrcaFacil.Tests.Tutorial;

public class TutorialTests
{
    [Fact]
    public void SemMarca_NenhumaTelaFoiVista()
    {
        var memoria = new PreferenciasEmMemoria();

        foreach (var tela in TutorialCatalogo.Telas)
            Assert.False(TutorialProgresso.JaVisto(memoria, tela));
    }

    [Fact]
    public void MarcarUmaTela_NaoMarcaAsOutras_EResetarApagaSoOTutorial()
    {
        var memoria = new PreferenciasEmMemoria();
        memoria.Definir("Config.Idioma", "en");
        TutorialProgresso.MarcarVisto(memoria, TutorialCatalogo.Inicio);

        Assert.True(TutorialProgresso.JaVisto(memoria, TutorialCatalogo.Inicio));
        Assert.False(TutorialProgresso.JaVisto(memoria, TutorialCatalogo.Cesta));
        Assert.Equal("visto", memoria.Obter(TutorialProgresso.Chave(TutorialCatalogo.Inicio), ""));

        TutorialProgresso.ResetarTodos(memoria);

        Assert.False(TutorialProgresso.JaVisto(memoria, TutorialCatalogo.Inicio));
        Assert.Equal("en", memoria.Obter("Config.Idioma", ""));
    }

    [Theory]
    [InlineData("", TutorialCatalogo.Inicio)]
    [InlineData("/", TutorialCatalogo.Inicio)]
    [InlineData("lancamentos", TutorialCatalogo.Lancamentos)]
    [InlineData("lancamentos?mes=2026-01", TutorialCatalogo.Lancamentos)]
    [InlineData("lancamentos/novo", TutorialCatalogo.LancamentoForm)]
    [InlineData("lancamentos/editar/12", TutorialCatalogo.LancamentoForm)]
    [InlineData("cesta", TutorialCatalogo.Cesta)]
    [InlineData("cartoes", TutorialCatalogo.Cartoes)]
    [InlineData("categorias", TutorialCatalogo.Categorias)]
    [InlineData("orcamento", TutorialCatalogo.Orcamento)]
    [InlineData("metas", TutorialCatalogo.Metas)]
    [InlineData("relatorios", TutorialCatalogo.Relatorios)]
    [InlineData("perfil", TutorialCatalogo.Perfil)]
    [InlineData("configuracoes", TutorialCatalogo.Configuracoes)]
    [InlineData("/configuracoes#fim", TutorialCatalogo.Configuracoes)]
    [InlineData("sobre", null)]
    [InlineData("logs", null)]
    public void TelaDaRota_MapeiaOTour(string relativo, string? tela)
    {
        Assert.Equal(tela, TutorialCatalogo.TelaDaRota(relativo));
    }

    [Fact]
    public void TodaTela_TemPasso_ETodaChaveExisteNosTresIdiomas()
    {
        var culturas = new[]
        {
            CultureInfo.GetCultureInfo("pt-BR"),
            CultureInfo.GetCultureInfo("en"),
            CultureInfo.GetCultureInfo("es")
        };

        Assert.NotEmpty(TutorialCatalogo.Telas);

        foreach (var tela in TutorialCatalogo.Telas)
        {
            var passos = TutorialCatalogo.Passos(tela);
            Assert.NotEmpty(passos);
            Assert.Contains(passos, passo => passo.Alvo.Length == 0);
        }

        foreach (var chave in TutorialCatalogo.Chaves())
        {
            foreach (var cultura in culturas)
            {
                var texto = Textos.Obter(chave, cultura);
                Assert.False(string.IsNullOrWhiteSpace(texto), $"Chave '{chave}' vazia em {cultura.Name}.");
                Assert.NotEqual(chave, texto);
            }
        }
    }

    [Fact]
    public void TodoAlvo_ExisteNumDataTourDaInterface()
    {
        var fontes = Directory.EnumerateFiles(RaizUi(), "*.razor", SearchOption.AllDirectories)
            .Select(File.ReadAllText)
            .ToArray();

        var alvos = TutorialCatalogo.Telas
            .SelectMany(TutorialCatalogo.Passos)
            .Select(passo => passo.Alvo)
            .Where(alvo => alvo.Length > 0)
            .Distinct(StringComparer.Ordinal);

        foreach (var alvo in alvos)
        {
            var marcas = new[]
            {
                $"data-tour=\"{alvo}\"",
                $"Tour=\"{alvo}\"",
                $"TourPrimario=\"{alvo}\""
            };
            Assert.Contains(fontes, fonte => marcas.Any(marca => fonte.Contains(marca, StringComparison.Ordinal)));
        }
    }

    private static string RaizUi()
    {
        var diretorio = new DirectoryInfo(AppContext.BaseDirectory);
        while (diretorio is not null)
        {
            var ui = Path.Combine(diretorio.FullName, "OrcaFacil");
            if (File.Exists(Path.Combine(diretorio.FullName, "OrcaFacil.slnx")) && Directory.Exists(ui))
                return ui;

            diretorio = diretorio.Parent;
        }

        throw new InvalidOperationException("Pasta da interface não encontrada.");
    }
}
