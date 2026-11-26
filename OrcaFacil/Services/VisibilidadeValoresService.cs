using OrcaFacil.Core.Tema;

namespace OrcaFacil.Services;

/// <summary>
/// Interruptor do olho: com os valores ocultos, as telas mostram só o esqueleto.
/// Na abertura do app o olho nasce aberto. A escolha de ocultar fica no Preferences
/// e vale para a próxima abertura.
/// </summary>
public sealed class VisibilidadeValoresService
{
    private const string Chave = "valores.visiveis";

    private readonly IPreferenciasSimples _preferencias;

    public VisibilidadeValoresService(IPreferenciasSimples preferencias)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        _preferencias = preferencias;
        Visiveis = preferencias.Obter(Chave, "1") != "0";
    }

    /// <summary>Olho aberto: os dados aparecem. Padrão na inicialização: aberto.</summary>
    public bool Visiveis { get; private set; }

    public event Action? Alterado;

    public void Alternar()
    {
        Visiveis = !Visiveis;
        _preferencias.Definir(Chave, Visiveis ? "1" : "0");
        Alterado?.Invoke();
    }
}
