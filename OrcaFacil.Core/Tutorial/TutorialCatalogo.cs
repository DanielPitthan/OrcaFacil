namespace OrcaFacil.Core.Tutorial;

/// <summary>
/// Telas com tour e a rota que abre cada uma. O texto mora no catálogo de idioma
/// (<c>Tutorial.*</c>); aqui só ficam o alvo na tela e a chave.
/// </summary>
public static class TutorialCatalogo
{
    public const string Inicio = "inicio";
    public const string Lancamentos = "lancamentos";
    public const string LancamentoForm = "lancamento-form";
    public const string Cesta = "cesta";
    public const string Cartoes = "cartoes";
    public const string Categorias = "categorias";
    public const string Orcamento = "orcamento";
    public const string Metas = "metas";
    public const string Relatorios = "relatorios";
    public const string Perfil = "perfil";
    public const string Configuracoes = "configuracoes";

    private static readonly string[] TelasInternas =
    [
        Inicio, Lancamentos, LancamentoForm, Cesta, Cartoes, Categorias,
        Orcamento, Metas, Relatorios, Perfil, Configuracoes
    ];

    public static IReadOnlyList<string> Telas => TelasInternas;

    private static readonly TutorialPasso[] PassosInicio =
    [
        new("", "Tutorial.Inicio.Intro.Titulo", "Tutorial.Inicio.Intro.Texto"),
        new("menu", "Tutorial.Inicio.Menu.Titulo", "Tutorial.Inicio.Menu.Texto"),
        new("nav", "Tutorial.Inicio.Navegacao.Titulo", "Tutorial.Inicio.Navegacao.Texto", AbreMenu: true),
        new("perfil-cabecalho", "Tutorial.Inicio.Perfil.Titulo", "Tutorial.Inicio.Perfil.Texto", AbreMenu: true),
        new("inicio-periodo", "Tutorial.Inicio.Periodo.Titulo", "Tutorial.Inicio.Periodo.Texto"),
        new("inicio-resumo", "Tutorial.Inicio.Resumo.Titulo", "Tutorial.Inicio.Resumo.Texto"),
        new("inicio-detalhes", "Tutorial.Inicio.Detalhes.Titulo", "Tutorial.Inicio.Detalhes.Texto"),
        new("inicio-novo", "Tutorial.Inicio.Novo.Titulo", "Tutorial.Inicio.Novo.Texto")
    ];

    private static readonly TutorialPasso[] PassosLancamentos =
    [
        new("", "Tutorial.Lancamentos.Intro.Titulo", "Tutorial.Lancamentos.Intro.Texto"),
        new("lanc-mes", "Tutorial.Lancamentos.Mes.Titulo", "Tutorial.Lancamentos.Mes.Texto"),
        new("lanc-resumo", "Tutorial.Lancamentos.Resumo.Titulo", "Tutorial.Lancamentos.Resumo.Texto"),
        new("lanc-filtros", "Tutorial.Lancamentos.Filtros.Titulo", "Tutorial.Lancamentos.Filtros.Texto"),
        new("lanc-lista", "Tutorial.Lancamentos.Lista.Titulo", "Tutorial.Lancamentos.Lista.Texto"),
        new("lanc-novo", "Tutorial.Lancamentos.Novo.Titulo", "Tutorial.Lancamentos.Novo.Texto")
    ];

    private static readonly TutorialPasso[] PassosLancamentoForm =
    [
        new("", "Tutorial.Lancamento.Intro.Titulo", "Tutorial.Lancamento.Intro.Texto"),
        new("lanc-form", "Tutorial.Lancamento.Campos.Titulo", "Tutorial.Lancamento.Campos.Texto"),
        new("lanc-salvar", "Tutorial.Lancamento.Salvar.Titulo", "Tutorial.Lancamento.Salvar.Texto")
    ];

    private static readonly TutorialPasso[] PassosCesta =
    [
        new("", "Tutorial.Cesta.Intro.Titulo", "Tutorial.Cesta.Intro.Texto"),
        new("cesta-mes", "Tutorial.Cesta.Mes.Titulo", "Tutorial.Cesta.Mes.Texto"),
        new("cesta-leitura", "Tutorial.Cesta.Leitura.Titulo", "Tutorial.Cesta.Leitura.Texto"),
        new("cesta-lista", "Tutorial.Cesta.Lista.Titulo", "Tutorial.Cesta.Lista.Texto"),
        new("cesta-acoes", "Tutorial.Cesta.Acoes.Titulo", "Tutorial.Cesta.Acoes.Texto")
    ];

    private static readonly TutorialPasso[] PassosCartoes =
    [
        new("", "Tutorial.Cartoes.Intro.Titulo", "Tutorial.Cartoes.Intro.Texto"),
        new("cartoes-lista", "Tutorial.Cartoes.Lista.Titulo", "Tutorial.Cartoes.Lista.Texto"),
        new("cartoes-novo", "Tutorial.Cartoes.Novo.Titulo", "Tutorial.Cartoes.Novo.Texto")
    ];

    private static readonly TutorialPasso[] PassosCategorias =
    [
        new("", "Tutorial.Categorias.Intro.Titulo", "Tutorial.Categorias.Intro.Texto"),
        new("categorias-lista", "Tutorial.Categorias.Lista.Titulo", "Tutorial.Categorias.Lista.Texto"),
        new("categorias-nova", "Tutorial.Categorias.Nova.Titulo", "Tutorial.Categorias.Nova.Texto")
    ];

    private static readonly TutorialPasso[] PassosOrcamento =
    [
        new("", "Tutorial.Orcamento.Intro.Titulo", "Tutorial.Orcamento.Intro.Texto"),
        new("orcamento-mes", "Tutorial.Orcamento.Mes.Titulo", "Tutorial.Orcamento.Mes.Texto"),
        new("orcamento-lista", "Tutorial.Orcamento.Lista.Titulo", "Tutorial.Orcamento.Lista.Texto"),
        new("orcamento-acoes", "Tutorial.Orcamento.Acoes.Titulo", "Tutorial.Orcamento.Acoes.Texto")
    ];

    private static readonly TutorialPasso[] PassosMetas =
    [
        new("", "Tutorial.Metas.Intro.Titulo", "Tutorial.Metas.Intro.Texto"),
        new("metas-lista", "Tutorial.Metas.Lista.Titulo", "Tutorial.Metas.Lista.Texto"),
        new("metas-nova", "Tutorial.Metas.Nova.Titulo", "Tutorial.Metas.Nova.Texto")
    ];

    private static readonly TutorialPasso[] PassosRelatorios =
    [
        new("", "Tutorial.Relatorios.Intro.Titulo", "Tutorial.Relatorios.Intro.Texto"),
        new("rel-filtros", "Tutorial.Relatorios.Filtros.Titulo", "Tutorial.Relatorios.Filtros.Texto"),
        new("rel-resultado", "Tutorial.Relatorios.Resultado.Titulo", "Tutorial.Relatorios.Resultado.Texto")
    ];

    private static readonly TutorialPasso[] PassosPerfil =
    [
        new("", "Tutorial.Perfil.Intro.Titulo", "Tutorial.Perfil.Intro.Texto"),
        new("perfil-foto", "Tutorial.Perfil.Foto.Titulo", "Tutorial.Perfil.Foto.Texto"),
        new("perfil-dados", "Tutorial.Perfil.Dados.Titulo", "Tutorial.Perfil.Dados.Texto")
    ];

    private static readonly TutorialPasso[] PassosConfiguracoes =
    [
        new("", "Tutorial.Config.Intro.Titulo", "Tutorial.Config.Intro.Texto"),
        new("config-preferencias", "Tutorial.Config.Preferencias.Titulo", "Tutorial.Config.Preferencias.Texto"),
        new("config-abas", "Tutorial.Config.Abas.Titulo", "Tutorial.Config.Abas.Texto")
    ];

    private static readonly string[] ChavesInterface =
    [
        "Tutorial.Proximo",
        "Tutorial.Voltar",
        "Tutorial.Pular",
        "Tutorial.Concluir",
        "Tutorial.Progresso",
        "Tutorial.Secao",
        "Tutorial.SecaoDescricao",
        "Tutorial.Rever",
        "Tutorial.Reiniciado"
    ];

    public static IReadOnlyList<TutorialPasso> Passos(string tela) => tela switch
    {
        Inicio => PassosInicio,
        Lancamentos => PassosLancamentos,
        LancamentoForm => PassosLancamentoForm,
        Cesta => PassosCesta,
        Cartoes => PassosCartoes,
        Categorias => PassosCategorias,
        Orcamento => PassosOrcamento,
        Metas => PassosMetas,
        Relatorios => PassosRelatorios,
        Perfil => PassosPerfil,
        Configuracoes => PassosConfiguracoes,
        _ => []
    };

    /// <summary>
    /// Caminho relativo à raiz do app, com ou sem query. Rota desconhecida não tem tour.
    /// </summary>
    public static string? TelaDaRota(string relativo)
    {
        ArgumentNullException.ThrowIfNull(relativo);
        var caminho = relativo.Split('?', '#')[0].Trim().Trim('/');
        if (caminho.Length == 0)
            return Inicio;

        if (caminho.Equals("lancamentos/novo", StringComparison.OrdinalIgnoreCase)
            || caminho.Equals("lancamentos/editar", StringComparison.OrdinalIgnoreCase)
            || caminho.StartsWith("lancamentos/editar/", StringComparison.OrdinalIgnoreCase))
            return LancamentoForm;

        return caminho.ToLowerInvariant() switch
        {
            "lancamentos" => Lancamentos,
            "cesta" => Cesta,
            "cartoes" => Cartoes,
            "categorias" => Categorias,
            "orcamento" => Orcamento,
            "metas" => Metas,
            "relatorios" => Relatorios,
            "perfil" => Perfil,
            "configuracoes" => Configuracoes,
            _ => null
        };
    }

    /// <summary>Chaves de botões, da seção em Configurações e de cada passo.</summary>
    public static IEnumerable<string> Chaves()
    {
        foreach (var chave in ChavesInterface)
            yield return chave;

        foreach (var tela in TelasInternas)
        {
            foreach (var passo in Passos(tela))
            {
                yield return passo.ChaveTitulo;
                yield return passo.ChaveTexto;
            }
        }
    }
}
