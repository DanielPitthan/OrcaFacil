using System.Globalization;

namespace OrcaFacil.Core.Idioma;

/// <summary>
/// Números e datas sempre no formato pt-BR (1.234,56), qualquer que seja o idioma da
/// interface. O símbolo da moeda é o que a pessoa escolheu (R$, $, € ou outro) e mora
/// em <see cref="Atual"/>, a mesma instância que <c>CurrentCulture</c> aponta — trocá-lo
/// vale na hora para todo <c>ToString("C")</c>, sem depender da thread.
/// <see cref="PtBr"/> continua somente leitura para leitura de valores digitados e para
/// o catálogo de textos, que não pode herdar um símbolo personalizado.
/// </summary>
public static class CulturaMoeda
{
    public static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>Cópia editável de pt-BR; só o símbolo muda.</summary>
    public static CultureInfo Atual { get; } = (CultureInfo)PtBr.Clone();

    public static string Simbolo => Atual.NumberFormat.CurrencySymbol;

    /// <summary>Troca o símbolo exibido. Símbolo vazio ou nulo volta para o padrão.</summary>
    public static void DefinirSimbolo(string? simbolo)
    {
        Atual.NumberFormat.CurrencySymbol = Moedas.Normalizar(simbolo);
    }
}
