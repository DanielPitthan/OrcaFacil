namespace OrcaFacil.Components.Shared;

/// <summary>Retângulo vindo do WebView, em pixels da viewport.</summary>
public sealed class RetanguloTutorial
{
    public double Top { get; set; }
    public double Left { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Vw { get; set; }
    public double Vh { get; set; }
}

internal static class TutorialCartao
{
    public static string? Foco(RetanguloTutorial? ret)
    {
        if (ret is null)
            return null;

        return Invariant(
            $"top:{ret.Top - 8:0}px;left:{ret.Left - 8:0}px;width:{ret.Width + 16:0}px;height:{ret.Height + 16:0}px;");
    }

    /// <summary>
    /// Fixo na viewport, no lado oposto ao destaque: alvo embaixo → cartão no topo;
    /// alvo em cima → cartão no rodapé. Sem retângulo (intro), fica no rodapé.
    /// </summary>
    public static string Cartao(RetanguloTutorial? ret)
    {
        const string baseCss =
            "left:16px;right:16px;width:auto;max-width:26rem;margin-inline:auto;max-height:min(42vh,22rem);";

        if (ret is null || ret.Vh <= 0)
            return baseCss + "bottom:calc(16px + env(safe-area-inset-bottom, 0px));";

        var centro = ret.Top + (ret.Height / 2);
        if (centro >= ret.Vh / 2)
            return baseCss + "top:calc(16px + env(safe-area-inset-top, 0px));";

        return baseCss + "bottom:calc(16px + env(safe-area-inset-bottom, 0px));";
    }

    private static string Invariant(FormattableString texto) =>
        FormattableString.Invariant(texto);
}
