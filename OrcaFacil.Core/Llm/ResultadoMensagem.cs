namespace OrcaFacil.Core.Llm;

public enum TipoResultadoMensagem
{
    Ok,
    NaoAutorizado,
    Limite,
    Sobrecarga,
    Timeout,
    PedidoInvalido,
    RespostaInvalida,
    SemRede,
    Falha,
    ModeloSemVisao,
    SemPermissao
}

public enum ConfiancaLeitura
{
    Alta,
    Media,
    Baixa
}

/// <summary>Leitura de um comprovante. Quantidade e unidade são só apoio.</summary>
public sealed record ComprovanteLido(
    string? Loja,
    DateOnly? Data,
    decimal? TotalCupom,
    bool Legivel,
    IReadOnlyList<ItemComprovanteLido> Itens)
{
    public override string ToString() => "ComprovanteLido";
}

public sealed record ItemComprovanteLido(
    string DescricaoLida,
    string Produto,
    bool Reconhecido,
    decimal Preco,
    string? Quantidade,
    string? Unidade,
    decimal? Desconto,
    ConfiancaLeitura? Confianca,
    int? ProdutoId = null,
    bool ProdutoIdInformado = false,
    decimal? ConfiancaNumero = null)
{
    public override string ToString() => "ItemComprovanteLido";
}

/// <summary>
/// Resultado explícito de uma chamada. A mensagem é fixa: não carrega chave, corpo, imagem nem caminho.
/// </summary>
public sealed record ResultadoMensagem(
    TipoResultadoMensagem Tipo,
    string Mensagem,
    ComprovanteLido? Comprovante = null,
    TimeSpan? RetryAfter = null,
    DiagnosticoResposta? Diagnostico = null)
{
    // Frases fixas da leitura, no idioma da interface (catálogo OrcaFacil.Core.Idioma).
    // Produtor e consumidor leem a mesma propriedade, então as comparações por igualdade
    // seguem válidas dentro de um mesmo idioma.
    public static string TextoNaoAutorizado => Idioma.Textos.Obter("Leitura.NaoAutorizado");
    public static string TextoSemPermissao => Idioma.Textos.Obter("Leitura.SemPermissao");
    public static string TextoLimite => Idioma.Textos.Obter("Leitura.Limite");
    public static string TextoSobrecarga => Idioma.Textos.Obter("Leitura.Sobrecarga");
    public static string TextoTimeout => Idioma.Textos.Obter("Leitura.Timeout");
    public static string TextoPedidoInvalido => Idioma.Textos.Obter("Leitura.PedidoInvalido");
    public static string TextoChaveNaoInformada => Idioma.Textos.Obter("Leitura.ChaveNaoInformada");
    public static string TextoUrlNaoInformada => Idioma.Textos.Obter("Leitura.UrlNaoInformada");
    public static string TextoModeloNaoInformado => Idioma.Textos.Obter("Leitura.ModeloNaoInformado");
    public static string TextoUrlInvalida => Idioma.Textos.Obter("Leitura.UrlInvalida");
    public static string TextoRespostaInvalida => Idioma.Textos.Obter("Leitura.RespostaInvalida");
    public static string TextoRespostaCortada => Idioma.Textos.Obter("Leitura.RespostaCortada");
    public static string TextoSemRede => Idioma.Textos.Obter("Leitura.SemRede");
    public static string TextoFalha => Idioma.Textos.Obter("Leitura.Falha");
    public static string TextoConexaoOk => Idioma.Textos.Obter("Leitura.ConexaoOk");

    /// <summary>Frase no idioma da interface; a aba se chama IA (pt) / AI (en, es).</summary>
    public static string TextoModeloSemVisao => Idioma.Textos.Obter("Leitura.ModeloSemVisao");

    public bool Sucesso => Tipo == TipoResultadoMensagem.Ok;

    public static ResultadoMensagem Ok(ComprovanteLido comprovante) =>
        new(TipoResultadoMensagem.Ok, string.Empty, comprovante);

    public static ResultadoMensagem ConexaoOk() =>
        new(TipoResultadoMensagem.Ok, TextoConexaoOk);

    public static ResultadoMensagem Falha(
        TipoResultadoMensagem tipo,
        string mensagem,
        TimeSpan? retryAfter = null,
        DiagnosticoResposta? diagnostico = null) =>
        new(tipo, mensagem, null, retryAfter, diagnostico);

    public override string ToString() => $"ResultadoMensagem({Tipo})";
}
