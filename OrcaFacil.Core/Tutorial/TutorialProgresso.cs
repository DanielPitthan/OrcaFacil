using OrcaFacil.Core.Tema;

namespace OrcaFacil.Core.Tutorial;

/// <summary>
/// Marca, em Preferences, que a pessoa já viu o tour de uma tela.
/// Separado de <c>app.abertura.configurada</c>: rever o tutorial não reabre o assistente.
/// </summary>
public static class TutorialProgresso
{
    public const string Prefixo = "app.tutorial.";
    public const string ValorVisto = "visto";

    public static string Chave(string tela)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tela);
        return Prefixo + tela;
    }

    public static bool JaVisto(IPreferenciasSimples preferencias, string tela)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        return string.Equals(
            preferencias.Obter(Chave(tela), string.Empty),
            ValorVisto,
            StringComparison.Ordinal);
    }

    public static void MarcarVisto(IPreferenciasSimples preferencias, string tela)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        preferencias.Definir(Chave(tela), ValorVisto);
    }

    /// <summary>Apaga a marca de todas as telas do catálogo. Outras preferências ficam.</summary>
    public static void ResetarTodos(IPreferenciasSimples preferencias)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        foreach (var tela in TutorialCatalogo.Telas)
            preferencias.Definir(Chave(tela), string.Empty);
    }
}
