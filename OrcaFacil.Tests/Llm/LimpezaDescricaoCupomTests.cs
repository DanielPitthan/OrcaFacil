using OrcaFacil.Core.Llm;

namespace OrcaFacil.Tests.Llm;

public class LimpezaDescricaoCupomTests
{
    [Fact]
    public void CupomCompleto_SobraSoONome()
    {
        Assert.Equal(
            "ACUCAR CARAVELA",
            LimpezaDescricaoCupom.Limpar("060 0789458116515215 3 ACUCAR CARAVELA UN T18,00%"));
    }

    [Fact]
    public void NomeLimpo_NaoMuda()
    {
        Assert.Equal("ARROZ BRANCO", LimpezaDescricaoCupom.Limpar("ARROZ BRANCO"));
        Assert.Equal("FEIJAO CARIOCA", LimpezaDescricaoCupom.Limpar("  FEIJAO   CARIOCA  "));
    }

    [Fact]
    public void CodigosNumericosEmQualquerPosicao_Saem()
    {
        Assert.Equal("CAFE TORRADO", LimpezaDescricaoCupom.Limpar("0789458116515215 CAFE 060 TORRADO 3"));
    }

    [Fact]
    public void SufixoFiscal_Sai_ComOuSemVirgula()
    {
        Assert.Equal("OLEO DE SOJA", LimpezaDescricaoCupom.Limpar("OLEO DE SOJA T18,00%"));
        Assert.Equal("OLEO DE SOJA", LimpezaDescricaoCupom.Limpar("OLEO DE SOJA T18%"));
        Assert.Equal("OLEO DE SOJA", LimpezaDescricaoCupom.Limpar("OLEO DE SOJA T7,60%"));
    }

    [Fact]
    public void UnidadeSolta_SoSaiNoFim()
    {
        Assert.Equal("ARROZ", LimpezaDescricaoCupom.Limpar("ARROZ UN"));
        Assert.Equal("ARROZ", LimpezaDescricaoCupom.Limpar("ARROZ KG"));
        Assert.Equal("ARROZ", LimpezaDescricaoCupom.Limpar("ARROZ PC"));
        Assert.Equal("ARROZ", LimpezaDescricaoCupom.Limpar("ARROZ CX"));
        Assert.Equal("ARROZ", LimpezaDescricaoCupom.Limpar("ARROZ LT"));
        Assert.Equal("ARROZ", LimpezaDescricaoCupom.Limpar("ARROZ un"));
        Assert.Equal("ARROZ", LimpezaDescricaoCupom.Limpar("ARROZ UN KG"));
        Assert.Equal("PC ARROZ", LimpezaDescricaoCupom.Limpar("PC ARROZ"));
        Assert.Equal("ARROZ CX MADEIRA", LimpezaDescricaoCupom.Limpar("ARROZ CX MADEIRA"));
    }

    [Fact]
    public void VazioOuNulo_ViraTextoVazio()
    {
        Assert.Equal("", LimpezaDescricaoCupom.Limpar(null));
        Assert.Equal("", LimpezaDescricaoCupom.Limpar(""));
        Assert.Equal("", LimpezaDescricaoCupom.Limpar("   "));
    }

    [Fact]
    public void SoCodigos_ViraTextoVazio()
    {
        Assert.Equal("", LimpezaDescricaoCupom.Limpar("060 3 UN T18,00%"));
    }

    [Fact]
    public void CodigoAlfanumerico_Permanece_QuantidadeSoltaSai()
    {
        Assert.Equal("MACARRAO ABC123", LimpezaDescricaoCupom.Limpar("MACARRAO ABC123"));
        Assert.Equal("BISCOITO PACOTES", LimpezaDescricaoCupom.Limpar("BISCOITO 8 PACOTES"));
    }

    [Fact]
    public void NormalizadorComprovante_AplicaALimpeza()
    {
        var comprovante = new ComprovanteLido(
            Loja: null,
            Data: null,
            TotalCupom: null,
            Legivel: true,
            Itens:
            [
                new ItemComprovanteLido(
                    DescricaoLida: "060 0789458116515215 3 ACUCAR CARAVELA UN T18,00%",
                    Produto: "",
                    Reconhecido: false,
                    Preco: 4.59m,
                    Quantidade: null,
                    Unidade: null,
                    Desconto: null,
                    Confianca: null)
            ]);

        var normalizado = NormalizadorComprovante.Normalizar(comprovante, []);
        var linha = Assert.Single(normalizado.Linhas);
        Assert.True(linha.NaoIdentificado);
        Assert.Equal("ACUCAR CARAVELA", linha.DescricaoLida);
        Assert.Equal("ACUCAR CARAVELA", linha.Nome);
        Assert.Equal("Não identificado: ACUCAR CARAVELA", linha.Rotulo);
    }
}
