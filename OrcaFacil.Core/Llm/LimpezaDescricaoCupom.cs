namespace OrcaFacil.Core.Llm;

/// <summary>
/// Limpeza determinística do texto da linha do cupom. Tira códigos de barras,
/// contadores de item e quantidades soltas (<c>060</c>, <c>0789458116515215</c>,
/// <c>3</c>), sufixos fiscais (<c>T18,00%</c>) e as unidades soltas do fim
/// (<c>UN</c>, <c>KG</c>, <c>PC</c>, <c>CX</c>, <c>LT</c>). O que sobra é o texto
/// do produto para exibição, casamento com o catálogo e gravação.
/// </summary>
public static class LimpezaDescricaoCupom
{
    private static readonly string[] UnidadesSoltas = ["UN", "KG", "PC", "CX", "LT"];

    public static string Limpar(string? descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            return string.Empty;

        var tokens = descricao.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var mantidos = new List<string>(tokens.Length);
        foreach (var token in tokens)
        {
            if (EhCodigoOuNumero(token) || EhSufixoFiscal(token))
                continue;

            mantidos.Add(token);
        }

        while (mantidos.Count > 0 && EhUnidadeSolta(mantidos[^1]))
            mantidos.RemoveAt(mantidos.Count - 1);

        return string.Join(' ', mantidos);
    }

    /// <summary><c>060</c>, <c>0789458116515215</c>, <c>3</c>, <c>1,5</c>: só dígitos e no máximo um separador.</summary>
    private static bool EhCodigoOuNumero(string token)
    {
        var separador = false;
        var digitos = 0;
        foreach (var caractere in token)
        {
            if (char.IsDigit(caractere))
            {
                digitos++;
                continue;
            }

            if (caractere is ',' or '.' && !separador && digitos > 0)
            {
                separador = true;
                continue;
            }

            return false;
        }

        return digitos > 0;
    }

    /// <summary><c>T18,00%</c>, <c>T18%</c>, <c>T7,60%</c>: alíquota fiscal no fim da linha do cupom.</summary>
    private static bool EhSufixoFiscal(string token)
    {
        if (token.Length < 3 || token[0] != 'T' || token[^1] != '%' || !char.IsDigit(token[1]))
            return false;

        for (var i = 2; i < token.Length - 1; i++)
        {
            var caractere = token[i];
            if (!char.IsDigit(caractere) && caractere != ',')
                return false;
        }

        return true;
    }

    private static bool EhUnidadeSolta(string token) =>
        UnidadesSoltas.Contains(token, StringComparer.OrdinalIgnoreCase);
}
