namespace OrcaFacil.Core.Idioma;

/// <summary>
/// Símbolo da moeda de trabalho. As três principais vêm prontas; qualquer outro
/// símbolo curto também vale. O número continua no formato pt-BR (1.234,56):
/// só o símbolo muda, sem conversão de câmbio.
/// </summary>
public static class Moedas
{
    public const string ChavePreferencia = "Config.Moeda";

    public const string Padrao = "R$";

    public const int TamanhoMaximo = 5;

    /// <summary>As três principais, na ordem dos botões. O rótulo é chave do catálogo.</summary>
    public static readonly (string Simbolo, string ChaveRotulo)[] Principais =
    [
        ("R$", "Moeda.Real"),
        ("$", "Moeda.Dolar"),
        ("€", "Moeda.Euro")
    ];

    /// <summary>
    /// Corta espaços, aceita de 1 a <see cref="TamanhoMaximo"/> caracteres e recusa
    /// dígito, vírgula e ponto (quebrariam a leitura do valor). Inválido devolve
    /// <see cref="Padrao"/>.
    /// </summary>
    public static string Normalizar(string? simbolo)
    {
        var texto = simbolo?.Trim() ?? "";
        if (texto.Length is < 1 or > TamanhoMaximo)
            return Padrao;

        foreach (var caractere in texto)
        {
            if (char.IsDigit(caractere) || caractere is ',' or '.')
                return Padrao;
        }

        return texto;
    }

    /// <summary>True quando o texto é uma das três principais.</summary>
    public static bool EhPrincipal(string? simbolo)
        => Principais.Any(opcao => opcao.Simbolo == simbolo);
}
