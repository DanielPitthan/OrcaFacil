using OrcaFacil.Core.Data;
using OrcaFacil.Core.Tema;

namespace OrcaFacil.Core.Idioma;

/// <summary>
/// Marca da primeira abertura já configurada pelo assistente (idioma, tema,
/// notificações e foto). Quem atualiza o app e ainda não tem a marca vê o assistente uma vez.
/// </summary>
public static class AberturaInicial
{
    public const string ChavePreferencia = "app.abertura.configurada";

    public static bool EstaConfigurada(IPreferenciasSimples preferencias)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        return preferencias.Obter(ChavePreferencia, "") == "1";
    }

    public static void MarcarConfigurada(IPreferenciasSimples preferencias)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        preferencias.Definir(ChavePreferencia, "1");
    }

    /// <summary>O assistente aparece com a abertura pronta e a marca ainda não gravada.</summary>
    public static bool DeveMostrarAssistente(FaseInicializacao fase, IPreferenciasSimples preferencias)
        => fase == FaseInicializacao.Pronta && !EstaConfigurada(preferencias);

    /// <summary>O idioma é obrigatório: sem ele nem Continuar nem Pular concluem.</summary>
    public static bool PodeConcluir(string? idiomaEscolhido)
        => Idiomas.EhSuportado(idiomaEscolhido);
}
