namespace OrcaFacil.Services;

/// <summary>
/// Liga o tour ao layout: abrir ou fechar o menu durante um passo,
/// recomeçar a partir de Configurações e devolver o menu ao estado anterior.
/// </summary>
public sealed class TutorialSessao
{
    /// <summary>Pede o menu aberto ou fechado. Devolve true quando o estado mudou.</summary>
    public event Func<bool, Task<bool>>? MenuSolicitado;

    public event Action? ReinicioSolicitado;

    public event Action? Encerrado;

    public Task<bool> DefinirMenuAsync(bool aberto) =>
        MenuSolicitado?.Invoke(aberto) ?? Task.FromResult(false);

    public void SolicitarReinicio() => ReinicioSolicitado?.Invoke();

    public void NotificarEncerrado() => Encerrado?.Invoke();
}
