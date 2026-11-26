using System.Globalization;
using OrcaFacil.Core.Idioma;
using OrcaFacil.Core.Tema;
using OrcaFacil.Services.Interfaces;

namespace OrcaFacil.Services;

/// <summary>
/// Singleton do idioma da interface. Lê a preferência na construção (mesma regra da
/// abertura: preferência, aparelho, pt-BR) e aplica na cultura. <see cref="Definir"/>
/// persiste, reaplica e dispara <see cref="Alterado"/> para o layout redesenhar.
/// </summary>
public sealed class IdiomaAppService : IIdiomaAppService
{
    private readonly IPreferenciasSimples _preferencias;

    public IdiomaAppService(IPreferenciasSimples preferencias)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        _preferencias = preferencias;
        Atual = Idiomas.ResolverInicial(
            preferencias.Obter(Idiomas.ChavePreferencia, ""),
            CultureInfo.CurrentUICulture);
    }

    public string Atual { get; private set; }

    public event Action? Alterado;

    public void Definir(string codigo)
    {
        if (!Idiomas.EhSuportado(codigo))
            throw new ArgumentOutOfRangeException(nameof(codigo), codigo, "Idioma fora dos três suportados.");

        _preferencias.Definir(Idiomas.ChavePreferencia, codigo);
        if (Atual == codigo)
            return;

        Atual = codigo;
        Idiomas.Aplicar(codigo);
        Alterado?.Invoke();
    }
}
