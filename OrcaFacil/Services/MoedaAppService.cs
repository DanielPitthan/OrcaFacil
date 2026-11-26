using OrcaFacil.Core.Idioma;
using OrcaFacil.Core.Tema;
using OrcaFacil.Services.Interfaces;

namespace OrcaFacil.Services;

/// <summary>
/// Singleton do símbolo da moeda. Lê a preferência na construção e aplica na cultura.
/// <see cref="Definir"/> normaliza, persiste, reaplica e dispara <see cref="Alterado"/>.
/// </summary>
public sealed class MoedaAppService : IMoedaAppService
{
    private readonly IPreferenciasSimples _preferencias;

    public MoedaAppService(IPreferenciasSimples preferencias)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        _preferencias = preferencias;
        Atual = Moedas.Normalizar(preferencias.Obter(Moedas.ChavePreferencia, ""));
        CulturaMoeda.DefinirSimbolo(Atual);
    }

    public string Atual { get; private set; }

    public event Action? Alterado;

    public void Definir(string simbolo)
    {
        var normalizado = Moedas.Normalizar(simbolo);
        _preferencias.Definir(Moedas.ChavePreferencia, normalizado);
        if (Atual == normalizado)
            return;

        Atual = normalizado;
        CulturaMoeda.DefinirSimbolo(normalizado);
        Alterado?.Invoke();
    }
}
