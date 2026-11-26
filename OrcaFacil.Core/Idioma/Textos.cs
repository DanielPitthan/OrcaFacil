using System.Globalization;
using System.Resources;

namespace OrcaFacil.Core.Idioma;

/// <summary>
/// Catálogo da interface (pt-BR, en, es) nos Textos*.resx desta pasta.
/// Nos componentes Blazor entra por <c>IStringLocalizer&lt;Textos&gt;</c>;
/// no Core, onde não há injeção de dependência, usa <see cref="Obter(string)"/>.
/// A cultura lida é <see cref="Idiomas.CulturaAtual"/> (estática, não a da thread:
/// CurrentUICulture é AsyncLocal e não atravessa os callbacks do WebView);
/// moeda fica em <see cref="CulturaMoeda"/>.
/// </summary>
public sealed class Textos
{
    private static readonly ResourceManager Recursos =
        new("OrcaFacil.Core.Idioma.Textos", typeof(Textos).Assembly);

    /// <summary>Texto no idioma atual da interface. Chave ausente devolve a própria chave.</summary>
    public static string Obter(string chave)
        => Recursos.GetString(chave, Idiomas.CulturaAtual) ?? chave;

    public static string Obter(string chave, CultureInfo cultura)
    {
        ArgumentNullException.ThrowIfNull(cultura);
        return Recursos.GetString(chave, cultura) ?? chave;
    }

    /// <summary>
    /// Texto com placeholders ({0}, {1}...). Números e moeda seguem a regra do app:
    /// sempre pt-BR (<see cref="CulturaMoeda"/>), mesmo com a interface em outro idioma.
    /// </summary>
    public static string Obter(string chave, params object[] argumentos)
    {
        var texto = Obter(chave);
        return argumentos.Length == 0 ? texto : string.Format(CulturaMoeda.Atual, texto, argumentos);
    }

    /// <summary>Texto de uma cultura específica com placeholders formatados nela.</summary>
    public static string Obter(string chave, CultureInfo cultura, params object[] argumentos)
    {
        var texto = Obter(chave, cultura);
        return argumentos.Length == 0 ? texto : string.Format(cultura, texto, argumentos);
    }

    // Mensagens de erro do Core chegam à tela pelo texto pt-BR original (ex.: ex.Message
    // num snackbar). O mapa valor-pt → chave permite traduzi-las sem tocar cada throw.
    private static readonly Lazy<Dictionary<string, string>> ChavesPorTextoPt = new(() =>
    {
        var mapa = new Dictionary<string, string>(StringComparer.Ordinal);
        var conjunto = Recursos.GetResourceSet(CulturaMoeda.PtBr, createIfNotExists: true, tryParents: false);
        if (conjunto is null)
            return mapa;

        foreach (System.Collections.DictionaryEntry entrada in conjunto)
        {
            if (entrada.Key is string chave && entrada.Value is string valor && valor.Length > 0)
                mapa.TryAdd(valor, chave);
        }

        return mapa;
    });

    /// <summary>Chaves do catálogo (para o GetAllStrings do localizer).</summary>
    public static IEnumerable<string> Chaves()
    {
        var conjunto = Recursos.GetResourceSet(CulturaMoeda.PtBr, createIfNotExists: true, tryParents: false);
        if (conjunto is null)
            yield break;

        foreach (System.Collections.DictionaryEntry entrada in conjunto)
        {
            if (entrada.Key is string chave)
                yield return chave;
        }
    }

    /// <summary>
    /// Traduz uma mensagem produzida em pt-BR pelo Core (ex.: de uma exceção exibida).
    /// Se o texto for um valor do catálogo, devolve a versão no idioma da interface;
    /// senão devolve o texto como veio (mensagens com dados do usuário não se traduzem).
    /// </summary>
    public static string TraduzirExcecao(string? mensagemPt)
    {
        if (string.IsNullOrEmpty(mensagemPt))
            return mensagemPt ?? string.Empty;

        return ChavesPorTextoPt.Value.TryGetValue(mensagemPt, out var chave)
            ? Obter(chave)
            : mensagemPt;
    }
}
