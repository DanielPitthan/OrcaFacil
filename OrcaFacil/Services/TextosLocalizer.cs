using Microsoft.Extensions.Localization;
using OrcaFacil.Core.Idioma;

namespace OrcaFacil.Services;

/// <summary>
/// Localizer dos componentes Blazor sobre o mesmo catálogo de <see cref="Textos"/>.
/// Lê <see cref="Idiomas.CulturaAtual"/> (estática) em vez da cultura da thread:
/// <see cref="System.Globalization.CultureInfo.CurrentUICulture"/> é AsyncLocal e não
/// atravessa os callbacks do WebView — cada toque recomeça na cultura do dispatcher,
/// o que fazia a interface voltar para o idioma do aparelho no callback seguinte.
/// </summary>
public sealed class TextosLocalizer : IStringLocalizer<Textos>
{
    public LocalizedString this[string name] => new(name, Textos.Obter(name));

    public LocalizedString this[string name, params object[] arguments]
        => new(name, Textos.Obter(name, arguments));

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
        => Textos.Chaves().Select(chave => new LocalizedString(chave, Textos.Obter(chave)));
}
