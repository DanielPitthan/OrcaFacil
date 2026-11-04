using OrcaFacil.Core.Llm;

namespace OrcaFacil.Tests.Llm;

public class MesclarLeiturasComprovanteTests
{
    [Fact]
    public void UmaParte_DevolveAMesmaLeitura()
    {
        var unica = new ComprovanteLido(
            "Mercado",
            new DateOnly(2026, 11, 4),
            40m,
            true,
            [Item("Arroz", 10m), Item("Feijão", 30m)]);

        var mesclado = MesclarLeiturasComprovante.Mesclar([unica]);

        Assert.Same(unica, mesclado);
    }

    [Fact]
    public void VariasFotos_ConcatenaItens_EPrefereMetadadosVisiveis()
    {
        var topo = new ComprovanteLido(
            "Extra",
            new DateOnly(2026, 11, 1),
            null,
            true,
            [Item("Arroz", 12.5m)]);
        var meio = new ComprovanteLido(
            null,
            null,
            null,
            true,
            [Item("Feijão", 8m), Item("Arroz", 12.5m)]); // sobreposição do arroz
        var rodape = new ComprovanteLido(
            null,
            null,
            55.9m,
            false,
            [Item("Leite", 5.9m)]);

        var mesclado = MesclarLeiturasComprovante.Mesclar([topo, meio, rodape]);

        Assert.Equal("Extra", mesclado.Loja);
        Assert.Equal(new DateOnly(2026, 11, 1), mesclado.Data);
        Assert.Equal(55.9m, mesclado.TotalCupom);
        Assert.True(mesclado.Legivel);
        Assert.Equal(3, mesclado.Itens.Count);
        Assert.Equal(["Arroz", "Feijão", "Leite"], mesclado.Itens.Select(i => i.DescricaoLida).ToArray());
    }

    [Fact]
    public void InstrucaoDeTrecho_SoComMaisDeUmaFoto()
    {
        Assert.Equal(
            "Leia o comprovante da imagem e registre os dados com a ferramenta.",
            PedidoMensagem.InstrucaoDe(1, 1));
        Assert.Contains("foto 2 de 3", PedidoMensagem.InstrucaoDe(2, 3), StringComparison.Ordinal);
        Assert.Contains("papel comprido", PedidoMensagem.InstrucaoDe(2, 3), StringComparison.Ordinal);
    }

    [Fact]
    public void Carregando_ComVariasFotos_MostraProgresso()
    {
        Assert.Equal(MensagensLeituraComprovante.TextoCarregando, MensagensLeituraComprovante.Carregando().Mensagem);
        Assert.Equal("Lendo a foto 2 de 3…", MensagensLeituraComprovante.Carregando(2, 3).Mensagem);
    }

    private static ItemComprovanteLido Item(string descricao, decimal preco) =>
        new(descricao, descricao, true, preco, null, null, null, null);
}
