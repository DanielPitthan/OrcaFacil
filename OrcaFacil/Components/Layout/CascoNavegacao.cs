using Microsoft.AspNetCore.Components;

namespace OrcaFacil.Components.Layout;

/// <summary>
/// Permite que uma tela substitua o conteúdo da app bar sem criar um segundo toolbar.
/// </summary>
public sealed class CascoNavegacao
{
    public RenderFragment? Barra { get; private set; }

    public event Action? Alterado;

    /// <summary>A barra personalizada pede para abrir o drawer. O layout é quem guarda esse estado.</summary>
    public event Action? AlternarMenu;

    public void Definir(RenderFragment? barra)
    {
        Barra = barra;
        Alterado?.Invoke();
    }

    /// <summary>
    /// Limpa a barra só se ela ainda for a desta tela. Na navegação, a tela nova
    /// define a barra dela antes do Dispose da tela antiga: limpar sem checar o
    /// dono apagaria a barra recém-definida. A tela precisa guardar o fragmento
    /// num campo e passar a mesma instância, porque cada acesso à propriedade
    /// cria um delegate novo.
    /// </summary>
    public void LimparSeDono(RenderFragment barra)
    {
        if (!ReferenceEquals(Barra, barra))
            return;

        Barra = null;
        Alterado?.Invoke();
    }

    public void SolicitarMenu() => AlternarMenu?.Invoke();

    public void Atualizar() => Alterado?.Invoke();
}
