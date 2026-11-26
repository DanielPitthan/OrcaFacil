using OrcaFacil.Core.Armazenamento.Espelho.Pasta;
using OrcaFacil.Core.Llm;

namespace OrcaFacil.Core.Tema;

/// <summary>
/// Apaga as preferências gravadas e devolve <c>Config.Tema</c> como estava.
/// A URI da pasta do espelho também fica: redefinir o tema não desliga o espelho.
/// O cofre é obrigatório: sem ele, "Limpar tudo" deixaria a chave da API no SecureStorage.
/// <c>Preferences.Clear</c> não alcança esse arquivo.
/// <c>ConfiguracaoService.Redefinir</c> só delega para este método.
/// </summary>
public interface IRedefinicaoPreferencias
{
    /// <summary>
    /// <c>true</c> quando a chave foi apagada (ou já não estava).
    /// <c>false</c> quando o cofre falhou e a chave pode ter ficado.
    /// Tema e URI do espelho já foram devolvidos. Pode ser chamado de novo.
    /// </summary>
    Task<bool> Redefinir();
}

/// <summary>
/// Chave <c>Config.Tema</c>. O padrão é Automático e só é gravado quando alguém escolhe.
/// <see cref="Redefinir"/> apaga as outras preferências, devolve esta chave como estava,
/// preserva <see cref="UriEscolhaPasta.ChavePreferencia"/>, o idioma da interface
/// (<c>Config.Idioma</c>), o símbolo da moeda (<c>Config.Moeda</c>) e a marca de abertura já configurada
/// (<c>app.abertura.configurada</c>), e chama <see cref="ICofreChaveApi.RemoverTudo"/>.
/// </summary>
public sealed class PreferenciasTema : IRedefinicaoPreferencias
{
    public const string Chave = "Config.Tema";

    private readonly IPreferenciasSimples _preferencias;
    private readonly ICofreChaveApi _cofre;

    public PreferenciasTema(IPreferenciasSimples preferencias, ICofreChaveApi cofre)
    {
        ArgumentNullException.ThrowIfNull(preferencias);
        ArgumentNullException.ThrowIfNull(cofre);
        _preferencias = preferencias;
        _cofre = cofre;
    }

    public TemaPreferido Tema
    {
        get => MapeamentoTema.Interpretar(_preferencias.Obter(Chave, MapeamentoTema.TextoAutomatico));
        set => _preferencias.Definir(Chave, MapeamentoTema.ParaTexto(value));
    }

    public async Task<bool> Redefinir()
    {
        var preservar = _preferencias.Contem(Chave);
        var texto = preservar ? _preferencias.Obter(Chave, MapeamentoTema.TextoAutomatico) : null;
        var preservarPasta = _preferencias.Contem(UriEscolhaPasta.ChavePreferencia);
        var uriPasta = preservarPasta ? _preferencias.Obter(UriEscolhaPasta.ChavePreferencia, "") : null;
        // "Limpar tudo" não pode perder o idioma nem repetir o assistente da primeira vez.
        var preservarIdioma = _preferencias.Contem(Idioma.Idiomas.ChavePreferencia);
        var idioma = preservarIdioma ? _preferencias.Obter(Idioma.Idiomas.ChavePreferencia, Idioma.Idiomas.Padrao) : null;
        var preservarMoeda = _preferencias.Contem(Idioma.Moedas.ChavePreferencia);
        var moeda = preservarMoeda ? _preferencias.Obter(Idioma.Moedas.ChavePreferencia, Idioma.Moedas.Padrao) : null;
        var aberturaConfigurada = _preferencias.Contem(Idioma.AberturaInicial.ChavePreferencia);
        _preferencias.Limpar();
        if (preservar)
            _preferencias.Definir(Chave, texto ?? MapeamentoTema.TextoAutomatico);
        if (preservarPasta)
            _preferencias.Definir(UriEscolhaPasta.ChavePreferencia, uriPasta ?? "");
        if (preservarIdioma)
            _preferencias.Definir(Idioma.Idiomas.ChavePreferencia, idioma ?? Idioma.Idiomas.Padrao);
        if (preservarMoeda)
            _preferencias.Definir(Idioma.Moedas.ChavePreferencia, moeda ?? Idioma.Moedas.Padrao);
        if (aberturaConfigurada)
            Idioma.AberturaInicial.MarcarConfigurada(_preferencias);

        // Tema e pasta já voltaram. A falha do cofre não desfaz isso e não derruba a limpeza.
        try
        {
            return await _cofre.RemoverTudo();
        }
        catch (Exception)
        {
            return false;
        }
    }
}
