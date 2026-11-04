using System.Globalization;

namespace OrcaFacil.Core.Llm;

/// <summary>
/// Junta leituras de várias fotos do mesmo cupom. Cada foto vai sozinha à IA;
/// aqui só entram os <see cref="ComprovanteLido"/> já interpretados.
/// </summary>
public static class MesclarLeiturasComprovante
{
    /// <summary>Teto de fotos por leitura. Evita estouro de custo e de tempo.</summary>
    public const int MaximoFotos = 8;

    public static ComprovanteLido Mesclar(IReadOnlyList<ComprovanteLido> partes)
    {
        ArgumentNullException.ThrowIfNull(partes);
        if (partes.Count == 0)
            throw new ArgumentException("Informe ao menos uma leitura.", nameof(partes));

        if (partes.Count == 1)
            return partes[0] ?? throw new ArgumentException("A leitura não pode ser nula.", nameof(partes));

        string? loja = null;
        DateOnly? data = null;
        decimal? total = null;
        var legivel = false;
        var itens = new List<ItemComprovanteLido>();
        var vistos = new HashSet<string>(StringComparer.Ordinal);

        foreach (var parte in partes)
        {
            if (parte is null)
                throw new ArgumentException("A leitura não pode ser nula.", nameof(partes));

            if (loja is null && !string.IsNullOrWhiteSpace(parte.Loja))
                loja = parte.Loja.Trim();

            data ??= parte.Data;

            // O total impresso costuma estar no rodapé — a última foto que trouxer ganha.
            if (parte.TotalCupom is decimal cupom)
                total = cupom;

            if (parte.Legivel)
                legivel = true;

            foreach (var item in parte.Itens ?? [])
            {
                if (item is null)
                    continue;

                if (!vistos.Add(ChaveSobreposicao(item)))
                    continue;

                itens.Add(item);
            }
        }

        if (itens.Count > 0)
            legivel = true;

        return new ComprovanteLido(loja, data, total, legivel, itens);
    }

    /// <summary>
    /// Mesma linha em fotos com sobreposição: descrição, preço, quantidade, unidade e id.
    /// </summary>
    private static string ChaveSobreposicao(ItemComprovanteLido item)
    {
        var preco = item.Preco.ToString(CultureInfo.InvariantCulture);
        var id = item.ProdutoIdInformado ? item.ProdutoId?.ToString(CultureInfo.InvariantCulture) : null;
        return string.Join(
            '\u001f',
            (item.DescricaoLida ?? string.Empty).Trim(),
            preco,
            (item.Quantidade ?? string.Empty).Trim(),
            (item.Unidade ?? string.Empty).Trim(),
            id ?? string.Empty);
    }
}
