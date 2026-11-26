using System.Globalization;

namespace OrcaFacil.Core.Idioma;

/// <summary>
/// Os três idiomas da interface. Só a cultura de interface muda: moeda e números
/// ficam sempre em pt-BR (real), ver <see cref="CulturaMoeda"/>.
/// </summary>
public static class Idiomas
{
    public const string ChavePreferencia = "Config.Idioma";

    public const string Padrao = "pt-BR";

    public static readonly string[] Suportados = ["pt-BR", "en", "es"];

    /// <summary>
    /// Cultura da interface lida por todo o app (catálogo, meses, frases). É estática
    /// de propósito: <see cref="CultureInfo.CurrentUICulture"/> é AsyncLocal e não
    /// atravessa os callbacks do WebView — cada toque começa na cultura do dispatcher.
    /// <see cref="Textos.Obter(string)"/> e o localizer dos componentes leem daqui,
    /// então o idioma escolhido vale em qualquer thread ou contexto de execução.
    /// </summary>
    public static CultureInfo CulturaAtual { get; private set; } = CultureInfo.GetCultureInfo(Padrao);

    public static bool EhSuportado(string? codigo)
        => codigo is not null && Suportados.Contains(codigo, StringComparer.Ordinal);

    /// <summary>Preferência gravada; senão o aparelho quando é um dos três; senão pt-BR.</summary>
    public static string ResolverInicial(string? preferido, CultureInfo culturaAparelho)
    {
        if (EhSuportado(preferido))
            return preferido!;

        return DoAparelho(culturaAparelho) ?? Padrao;
    }

    /// <summary>pt* vira pt-BR, en* vira en, es* vira es. Qualquer outro devolve null.</summary>
    public static string? DoAparelho(CultureInfo cultura)
    {
        ArgumentNullException.ThrowIfNull(cultura);
        return cultura.TwoLetterISOLanguageName switch
        {
            "pt" => "pt-BR",
            "en" => "en",
            "es" => "es",
            _ => null
        };
    }

    /// <summary>
    /// Muda só a cultura de interface, nesta thread e nas próximas.
    /// A cultura de formatação (moeda e números) não é tocada.
    /// </summary>
    public static void Aplicar(string codigo)
    {
        if (!EhSuportado(codigo))
            throw new ArgumentOutOfRangeException(nameof(codigo), codigo, "Idioma fora dos três suportados.");

        var cultura = CultureInfo.GetCultureInfo(codigo);
        CulturaAtual = cultura;
        CultureInfo.CurrentUICulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;
    }
}
