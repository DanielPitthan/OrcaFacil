using System.Globalization;
using OrcaFacil.Core.Dtos;
using OrcaFacil.Core.Entities;
using OrcaFacil.Core.Idioma;
using OrcaFacil.Core.Services;

namespace OrcaFacil.Core.Lancamentos;

public enum TomMensagemImportacaoFatura
{
    Neutro,
    Aviso,
    Erro
}

public sealed record MensagemImportacaoFaturaCsv(string Texto, TomMensagemImportacaoFatura Tom);

public sealed record LinhaImportacaoFaturaCsvTela(
    int Numero,
    int CategoriaId,
    string Titulo,
    string Subtitulo,
    string Valor,
    bool EhEstorno,
    bool Duplicata,
    bool Selecionada,
    string? EscolhaDuplicata,
    string Aria);

public sealed record ErroImportacaoFaturaCsvTela(int Numero, string Coluna, string Mensagem, string Texto);

public sealed record TotaisImportacaoFaturaCsvTela(
    decimal Compras,
    decimal Estornos,
    decimal Liquido,
    string ComprasTexto,
    string EstornosTexto,
    string LiquidoTexto,
    bool EstornosEmCredito);

public sealed record VistaImportacaoFaturaCsv(
    IReadOnlyList<LinhaImportacaoFaturaCsvTela> Linhas,
    IReadOnlyList<ErroImportacaoFaturaCsvTela> Erros,
    TotaisImportacaoFaturaCsvTela Totais,
    MensagemImportacaoFaturaCsv? Bloqueio,
    string? AvisoDuplicata,
    string TextoSelecao,
    bool PodeConfirmar);

/// <summary>
/// Ignora o segundo toque enquanto o primeiro ainda não terminou.
/// A tela desabilita o botão; esta trava cobre o toque que chega no mesmo instante.
/// </summary>
public sealed class GuardaToque
{
    public bool EmAndamento { get; private set; }

    public bool Tentar()
    {
        if (EmAndamento)
            return false;

        EmAndamento = true;
        return true;
    }

    public void Liberar() => EmAndamento = false;
}

/// <summary>
/// O que a tela de importação mostra e decide, sem arquivo nem banco.
/// A duplicata da prévia pode ser da fatura ou de uma linha anterior do próprio arquivo.
/// Se a linha anterior sair da seleção, a seguinte deixa de ser duplicata e pode entrar.
/// </summary>
public static class ImportacaoFaturaCsvApresentacao
{
    public static string TextoAcao => Textos.Obter("Csv.AcaoImportar");
    public static string TextoBaixarModelo => Textos.Obter("Csv.BaixarModelo");
    public static string TextoEscolherArquivo => Textos.Obter("Csv.EscolherArquivo");
    public static string TextoConfirmar => Textos.Obter("Csv.ConfirmarImportacao");
    public static string TextoLendo => Textos.Obter("Csv.LendoArquivo");
    public static string TextoImportando => Textos.Obter("Csv.Importando");
    public static string Titulo => Textos.Obter("Csv.Titulo");
    public static string TituloCompartilharModelo => Textos.Obter("Csv.TituloCompartilharModelo");

    public static string MensagemSalvarAntes => Textos.Obter("Csv.SalvarAntes");
    public static string MensagemMesFechado => Textos.Obter("Csv.MesFechado");
    public static string MensagemNadaSelecionado => Textos.Obter("Csv.NadaSelecionado");
    public static string MensagemSemLinhas => Textos.Obter("Csv.SemLinhas");
    public static string MensagemLinhasComErro => Textos.Obter("Erro.ArquivoComErros");
    public static string MensagemIncluirDuplicata => Textos.Obter("Csv.IncluirDuplicata");
    public static string MensagemEscolhaArquivo => Textos.Obter("Csv.EscolhaArquivo");
    public static string MensagemFalha => Textos.Obter("Csv.FalhaImportacao");
    public static string MensagemSeletor => Textos.Obter("Cesta.SeletorArquivosFalha");

    public static string MensagemFalhaModelo(string detalhe)
        => Textos.Obter("Csv.FalhaModelo", Textos.TraduzirExcecao(detalhe));

    public static byte[] BytesDoModelo()
        => FaturaCsvLayout.Codificar(FaturaCsvLayout.GerarModelo());

    public static HashSet<int> SelecaoInicial(PreviaImportacaoFaturaCsv previa)
    {
        ArgumentNullException.ThrowIfNull(previa);
        return previa.LinhasValidas.Where(l => !l.Duplicada).Select(l => l.Numero).ToHashSet();
    }

    public static HashSet<int> Alternar(IReadOnlySet<int> selecionadas, int numero)
    {
        ArgumentNullException.ThrowIfNull(selecionadas);
        var proxima = selecionadas.ToHashSet();
        if (!proxima.Remove(numero))
            proxima.Add(numero);

        return proxima;
    }

    public static VistaImportacaoFaturaCsv Montar(
        PreviaImportacaoFaturaCsv previa,
        IReadOnlySet<int> selecionadas,
        CultureInfo cultura,
        bool mesFechadoNaTela = false)
    {
        ArgumentNullException.ThrowIfNull(previa);
        ArgumentNullException.ThrowIfNull(selecionadas);
        ArgumentNullException.ThrowIfNull(cultura);

        var classificadas = Classificar(previa.LinhasValidas, selecionadas);
        var importaveis = classificadas
            .Where(c => c.Selecionada && !c.DuplicataEfetiva)
            .Select(c => c.Linha)
            .ToList();
        var incluiDuplicata = classificadas.Any(c => c.Selecionada && c.DuplicataEfetiva);
        var bloqueio = Bloqueio(previa, classificadas, importaveis, mesFechadoNaTela);
        var aviso = classificadas.Any(c => c.Selecionada && c.DuplicataEfetiva)
            ? MensagemIncluirDuplicata
            : null;
        var marcadas = classificadas.Count(c => c.Selecionada);

        return new VistaImportacaoFaturaCsv(
            classificadas.Select(c => MontarLinha(c, cultura)).ToList(),
            previa.Erros.Select(MontarErro).ToList(),
            MontarTotais(incluiDuplicata ? [] : importaveis, cultura),
            bloqueio,
            aviso,
            classificadas.Count == 0 ? "" : Textos.Obter("Csv.LinhasSelecionadas", marcadas, classificadas.Count),
            PodeConfirmar: bloqueio is null);
    }

    public static PedidoConfirmacaoImportacaoFaturaCsv MontarPedido(
        PreviaImportacaoFaturaCsv previa,
        IReadOnlySet<int> selecionadas)
    {
        ArgumentNullException.ThrowIfNull(previa);
        ArgumentNullException.ThrowIfNull(selecionadas);

        var classificadas = Classificar(previa.LinhasValidas, selecionadas);
        if (classificadas.Any(c => c.Selecionada && c.DuplicataEfetiva))
        {
            var escolhidas = classificadas.Where(c => c.Selecionada).Select(c => c.Linha.Numero).ToList();
            return new PedidoConfirmacaoImportacaoFaturaCsv(escolhidas, IgnorarDuplicatas: false);
        }

        var novas = classificadas
            .Where(c => c.Selecionada && !c.DuplicataEfetiva)
            .Select(c => c.Linha.Numero)
            .ToList();
        return new PedidoConfirmacaoImportacaoFaturaCsv(novas, IgnorarDuplicatas: true);
    }

    public static int ContarDuplicatasIgnoradas(PreviaImportacaoFaturaCsv previa, IReadOnlySet<int> selecionadas)
    {
        ArgumentNullException.ThrowIfNull(previa);
        ArgumentNullException.ThrowIfNull(selecionadas);
        return Classificar(previa.LinhasValidas, selecionadas).Count(c => c.DuplicataEfetiva && !c.Selecionada);
    }

    public static string Resumo(int gravados, int duplicatasIgnoradas)
    {
        var itens = gravados == 1
            ? Textos.Obter("Csv.ResumoItemUm")
            : Textos.Obter("Csv.ResumoItens", gravados);
        var duplicatas = duplicatasIgnoradas == 1
            ? Textos.Obter("Csv.ResumoDuplicataUm")
            : Textos.Obter("Csv.ResumoDuplicatas", duplicatasIgnoradas);
        return Textos.Obter("Csv.ResumoFormato", itens, duplicatas);
    }

    public static string ResumoDaConfirmacao(
        ResultadoImportacaoFaturaCsv resultado,
        PreviaImportacaoFaturaCsv previa,
        IReadOnlySet<int> selecionadas)
    {
        ArgumentNullException.ThrowIfNull(resultado);
        return Resumo(
            resultado.Gravados,
            resultado.DuplicatasIgnoradas + ContarDuplicatasIgnoradas(previa, selecionadas));
    }

    public static void AplicarNaFatura(TransacaoFormModel modelo, decimal valor, IEnumerable<ItemLancamento>? itens)
    {
        ArgumentNullException.ThrowIfNull(modelo);
        modelo.Valor = valor;
        modelo.Itens = CopiarItens(itens);
    }

    public static List<ItemLancamentoFormModel> CopiarItens(IEnumerable<ItemLancamento>? itens)
        => (itens ?? [])
            .OrderBy(i => i.Ordem)
            .ThenBy(i => i.Id)
            .Select(i => new ItemLancamentoFormModel
            {
                Id = i.Id,
                Descricao = i.Descricao ?? string.Empty,
                Descritivo = i.Descritivo,
                Valor = i.Valor,
                EhEstorno = i.EhEstorno,
                Natureza = i.Natureza,
                ParcelaAtual = i.ParcelaAtual,
                TotalParcelas = i.TotalParcelas,
                CategoriaId = i.CategoriaId,
                Ordem = i.Ordem,
                HashImportacao = i.HashImportacao
            })
            .ToList();

    private sealed record Classificacao(LinhaPreviaImportacaoFaturaCsv Linha, bool DuplicataEfetiva, bool Selecionada);

    private static List<Classificacao> Classificar(
        IReadOnlyList<LinhaPreviaImportacaoFaturaCsv> linhas,
        IReadOnlySet<int> selecionadas)
    {
        var daFatura = HashesDaFatura(linhas);
        var jaSelecionados = new HashSet<string>(StringComparer.Ordinal);
        var resultado = new List<Classificacao>(linhas.Count);
        foreach (var linha in linhas)
        {
            var efetiva = daFatura.Contains(linha.Hash) || jaSelecionados.Contains(linha.Hash);
            var marcada = selecionadas.Contains(linha.Numero);
            if (marcada && !efetiva)
                jaSelecionados.Add(linha.Hash);

            resultado.Add(new Classificacao(linha, efetiva, marcada));
        }

        return resultado;
    }

    /// <summary>
    /// Hash que já está na fatura: a primeira ocorrência no arquivo veio marcada como duplicata
    /// sem uma linha anterior com o mesmo hash.
    /// </summary>
    private static HashSet<string> HashesDaFatura(IReadOnlyList<LinhaPreviaImportacaoFaturaCsv> linhas)
    {
        var vistos = new HashSet<string>(StringComparer.Ordinal);
        var daFatura = new HashSet<string>(StringComparer.Ordinal);
        foreach (var linha in linhas)
        {
            if (linha.Duplicada && !vistos.Contains(linha.Hash))
                daFatura.Add(linha.Hash);

            vistos.Add(linha.Hash);
        }

        return daFatura;
    }

    private static MensagemImportacaoFaturaCsv? Bloqueio(
        PreviaImportacaoFaturaCsv previa,
        IReadOnlyList<Classificacao> classificadas,
        IReadOnlyList<LinhaPreviaImportacaoFaturaCsv> importaveis,
        bool mesFechadoNaTela)
    {
        if (!previa.ArquivoAceito)
        {
            return new MensagemImportacaoFaturaCsv(
                string.IsNullOrWhiteSpace(previa.ErroArquivo)
                    ? Textos.Obter("Csv.ArquivoIlegivel")
                    : previa.ErroArquivo,
                TomMensagemImportacaoFatura.Erro);
        }

        if (previa.Erros.Count > 0)
            return new MensagemImportacaoFaturaCsv(MensagemLinhasComErro, TomMensagemImportacaoFatura.Erro);

        if (previa.MesFechado || mesFechadoNaTela)
            return new MensagemImportacaoFaturaCsv(MensagemMesFechado, TomMensagemImportacaoFatura.Aviso);

        if (classificadas.Count == 0)
            return new MensagemImportacaoFaturaCsv(MensagemSemLinhas, TomMensagemImportacaoFatura.Aviso);

        var incluiDuplicata = classificadas.Any(c => c.Selecionada && c.DuplicataEfetiva);
        var temNova = classificadas.Any(c => c.Selecionada && !c.DuplicataEfetiva);
        if (incluiDuplicata || classificadas.All(c => c.DuplicataEfetiva))
            return null;

        if (!temNova)
            return new MensagemImportacaoFaturaCsv(MensagemNadaSelecionado, TomMensagemImportacaoFatura.Aviso);

        return LimiteDaFatura(previa.TotalFatura, previa.SomaItensAtual, importaveis);
    }

    /// <summary>
    /// A confirmação recusa o lote inteiro se a soma passar do total ou se o líquido ficar abaixo de R$ 0,01.
    /// O teto é o total gravado da fatura, o mesmo que a confirmação lê do banco.
    /// O valor digitado na tela e ainda não salvo fica de fora.
    /// Compra soma no teto; estorno abate o total e exige o mínimo.
    /// </summary>
    private static MensagemImportacaoFaturaCsv? LimiteDaFatura(
        decimal total,
        decimal soma,
        IReadOnlyList<LinhaPreviaImportacaoFaturaCsv> importaveis)
    {
        foreach (var linha in importaveis)
        {
            var magnitude = DinheiroEstorno.Arredondar(linha.Valor);
            if (!linha.EhEstorno)
            {
                soma += magnitude;
                if (soma > total)
                    return new MensagemImportacaoFaturaCsv(
                        ItensFaturaRegras.MensagemSomaAcimaDoTotal,
                        TomMensagemImportacaoFatura.Erro);

                continue;
            }

            total = DinheiroEstorno.Arredondar(total - magnitude);
            soma -= magnitude;
            if (total < ItensFaturaRegras.TotalMinimo)
                return new MensagemImportacaoFaturaCsv(
                    ItensFaturaRegras.MensagemTotalMinimo,
                    TomMensagemImportacaoFatura.Erro);

            if (soma > total)
                return new MensagemImportacaoFaturaCsv(
                    ItensFaturaRegras.MensagemSomaAcimaDoTotal,
                    TomMensagemImportacaoFatura.Erro);
        }

        return null;
    }

    private static LinhaImportacaoFaturaCsvTela MontarLinha(Classificacao classificacao, CultureInfo cultura)
    {
        var linha = classificacao.Linha;
        var titulo = FaturaCartaoEditor.TituloLinha(linha.Descritivo, linha.Descricao, linha.NomeCategoria, linha.EhEstorno);
        var detalhe = FaturaCartaoEditor.SubtituloLinha(
            linha.NomeCategoria, linha.EhEstorno, linha.Natureza, linha.ParcelaAtual, linha.TotalParcelas);
        var data = linha.Data.ToString("dd/MM/yyyy", cultura);
        string? escolha = null;
        var aria = classificacao.Selecionada
            ? Textos.Obter("Csv.AriaRemoverLinha", linha.Numero)
            : Textos.Obter("Csv.AriaIncluirLinha", linha.Numero);
        if (classificacao.DuplicataEfetiva)
        {
            escolha = classificacao.Selecionada ? Textos.Obter("Csv.Incluir") : Textos.Obter("Csv.Ignorar");
            aria = classificacao.Selecionada
                ? Textos.Obter("Csv.AriaIncluirDuplicata", linha.Numero)
                : Textos.Obter("Csv.AriaIgnorarDuplicata", linha.Numero);
        }

        return new LinhaImportacaoFaturaCsvTela(
            linha.Numero,
            linha.CategoriaId,
            titulo,
            Textos.Obter("Csv.SubtituloLinha", linha.Numero, data, detalhe),
            FormatadorMoeda.FormatarItemFatura(linha.Valor, linha.EhEstorno, cultura),
            linha.EhEstorno,
            classificacao.DuplicataEfetiva,
            classificacao.Selecionada,
            escolha,
            aria);
    }

    private static ErroImportacaoFaturaCsvTela MontarErro(FaturaCsv.ErroLinha erro)
        => new(
            erro.Numero,
            erro.Coluna,
            erro.Mensagem,
            Textos.Obter("Csv.TextoErroLinha", erro.Numero, erro.Coluna, erro.Mensagem));

    private static TotaisImportacaoFaturaCsvTela MontarTotais(
        IReadOnlyList<LinhaPreviaImportacaoFaturaCsv> importaveis,
        CultureInfo cultura)
    {
        var compras = DinheiroEstorno.Arredondar(importaveis.Where(l => !l.EhEstorno).Sum(l => l.Valor));
        var estornos = DinheiroEstorno.Arredondar(importaveis.Where(l => l.EhEstorno).Sum(l => l.Valor));
        var liquido = DinheiroEstorno.Arredondar(compras - estornos);
        var estornosEmCredito = estornos > 0;
        return new TotaisImportacaoFaturaCsvTela(
            compras,
            estornos,
            liquido,
            FormatadorMoeda.Formatar(compras, SinalMoeda.Neutro, cultura),
            estornosEmCredito
                ? FormatadorMoeda.Formatar(estornos, SinalMoeda.Credito, cultura)
                : FormatadorMoeda.Formatar(estornos, SinalMoeda.Neutro, cultura),
            FormatadorMoeda.FormatarSaldo(liquido, cultura),
            estornosEmCredito);
    }
}
