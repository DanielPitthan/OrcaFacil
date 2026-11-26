using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace OrcaFacil.Tests.Metas;

/// <summary>
/// O MetaService vive no app MAUI, fora do alcance de referência deste projeto.
/// Estes testes leem a fonte e garantem o contrato dos dois modos de
/// <c>AdicionarContribuicaoAsync</c>: ajuste define o valor total direto, sem
/// lançamento e sem valor negativo; contribuição soma e pode virar lançamento.
/// </summary>
public class MetaServiceContribuicaoFonteTests
{
    private static MethodDeclarationSyntax Metodo()
    {
        var fonte = File.ReadAllText(Path.Combine(EncontrarRaiz(), "OrcaFacil", "Services", "MetaService.cs"));
        var arvore = CSharpSyntaxTree.ParseText(fonte);
        return arvore.GetRoot()
            .DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .Single(metodo => metodo.Identifier.Text == "AdicionarContribuicaoAsync");
    }

    [Fact]
    public void ModoAjuste_DefineOValorTotal_EValidaNegativo()
    {
        var metodo = Metodo();
        var ajuste = metodo.DescendantNodes()
            .OfType<IfStatementSyntax>()
            .Single(se => se.Condition.ToString() == "dto.ModoAjuste");

        var texto = ajuste.Statement.ToString();
        Assert.Contains("dto.Valor < 0", texto, StringComparison.Ordinal);
        Assert.Contains("não pode ser negativo", texto, StringComparison.Ordinal);
        Assert.Contains("meta.ValorAtual = dto.Valor", texto, StringComparison.Ordinal);
        Assert.Contains("meta.Concluida = meta.ValorAtual >= meta.ValorAlvo", texto, StringComparison.Ordinal);
        Assert.DoesNotContain("RegistrarComoLancamento", texto, StringComparison.Ordinal);
        Assert.DoesNotContain("CriarAsync", texto, StringComparison.Ordinal);
        Assert.Contains(ajuste.Statement.DescendantNodes().OfType<ReturnStatementSyntax>(), _ => true);
    }

    [Fact]
    public void ModoContribuicao_Soma_ELancamentoContinuaOpcional()
    {
        var metodo = Metodo();

        Assert.Contains(
            metodo.DescendantNodes().OfType<AssignmentExpressionSyntax>(),
            atribuicao => atribuicao.IsKind(SyntaxKind.AddAssignmentExpression)
                && atribuicao.Left.ToString() == "meta.ValorAtual"
                && atribuicao.Right.ToString() == "dto.Valor");

        Assert.Contains("dto.RegistrarComoLancamento", metodo.ToString(), StringComparison.Ordinal);
        Assert.Contains("maior que zero", metodo.ToString(), StringComparison.Ordinal);

        var concluidas = metodo.DescendantNodes()
            .OfType<AssignmentExpressionSyntax>()
            .Count(atribuicao => atribuicao.ToString() == "meta.Concluida = meta.ValorAtual >= meta.ValorAlvo");
        Assert.Equal(2, concluidas);
    }

    [Fact]
    public void Modelo_ExpoeOModoAjuste()
    {
        var fonte = File.ReadAllText(Path.Combine(EncontrarRaiz(), "OrcaFacil.Core", "Dtos", "MetaFormModel.cs"));
        Assert.Contains("bool ModoAjuste", fonte, StringComparison.Ordinal);
    }

    private static string EncontrarRaiz()
    {
        var diretorio = new DirectoryInfo(AppContext.BaseDirectory);
        while (diretorio is not null)
        {
            if (File.Exists(Path.Combine(diretorio.FullName, "OrcaFacil.slnx")))
                return diretorio.FullName;

            diretorio = diretorio.Parent;
        }

        throw new InvalidOperationException("Raiz do repositório não encontrada.");
    }
}
