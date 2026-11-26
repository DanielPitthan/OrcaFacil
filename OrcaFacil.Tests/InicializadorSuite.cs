using System.Globalization;
using System.Runtime.CompilerServices;

// A cultura da interface é um estado estático do Core (Idiomas.CulturaAtual) e há
// testes que a mudam de propósito; em paralelo eles disputariam o mesmo valor.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace OrcaFacil.Tests;

/// <summary>
/// Fixa a cultura da suíte em pt-BR: as comparações de texto em português
/// não dependem do idioma da máquina que roda os testes.
/// </summary>
internal static class InicializadorSuite
{
    [ModuleInitializer]
    internal static void FixarCulturaPtBr()
    {
        var ptBr = CultureInfo.GetCultureInfo("pt-BR");
        CultureInfo.CurrentCulture = ptBr;
        CultureInfo.CurrentUICulture = ptBr;
        CultureInfo.DefaultThreadCurrentCulture = ptBr;
        CultureInfo.DefaultThreadCurrentUICulture = ptBr;
    }
}
