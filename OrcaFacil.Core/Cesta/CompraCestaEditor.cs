using OrcaFacil.Core.Dtos;
using OrcaFacil.Core.Idioma;

namespace OrcaFacil.Core.Cesta;

public enum ModoPagamentoCesta
{
    Dinheiro,
    Cartao,
    Dividido
}

public enum SituacaoCompraCesta
{
    Coberta,
    APagar
}

/// <summary>
/// Regras de rascunho da compra da cesta. A persistência continua em <see cref="CestaDespesaRegras"/>.
/// </summary>
public static class CompraCestaEditor
{
    public const int ProdutosEmDestaque = 6;

    public static decimal Saldo(decimal total, decimal beneficioInformado)
        => Math.Max(0, CestaDespesaRegras.Dinheiro(total) - CestaDespesaRegras.Dinheiro(beneficioInformado));

    public static (decimal Dinheiro, decimal Cartao) Pagamento(ModoPagamentoCesta modo, decimal saldo, decimal dinheiroInformado)
    {
        var dinheiro = modo switch
        {
            ModoPagamentoCesta.Cartao => 0,
            ModoPagamentoCesta.Dividido => CestaDespesaRegras.Dinheiro(dinheiroInformado),
            _ => saldo
        };
        return (dinheiro, saldo - dinheiro);
    }

    public static decimal Aproveitamento(decimal total, decimal beneficio)
        => total <= 0 ? 0 : beneficio / total * 100m;

    public static double PercentualBeneficio(decimal total, decimal beneficio)
        => total <= 0 ? 0 : (double)Math.Min(100m, beneficio / total * 100m);

    public static SituacaoCompraCesta? Situacao(decimal total, decimal beneficioInformado, decimal saldo)
    {
        if (total <= 0)
            return null;

        return saldo <= 0 && beneficioInformado >= total
            ? SituacaoCompraCesta.Coberta
            : SituacaoCompraCesta.APagar;
    }

    public static string RotuloSituacao(SituacaoCompraCesta situacao) => situacao switch
    {
        SituacaoCompraCesta.Coberta => Textos.Obter("Cesta.SituacaoCoberta"),
        _ => Textos.Obter("Cesta.APagar")
    };

    public static string TextoApoioBeneficio(bool usar)
        => Textos.Obter(usar ? "Cesta.ApoioBeneficioSim" : "Cesta.ApoioBeneficioNao");

    public static string Contagem(int quantidade) => quantidade switch
    {
        0 => Textos.Obter("Cesta.ContagemNenhum"),
        1 => Textos.Obter("Cesta.ContagemUm"),
        _ => Textos.Obter("Cesta.ContagemVarios", quantidade)
    };

    public static string Subtitulo(string? categoria)
        => string.IsNullOrWhiteSpace(categoria) ? "Sem categoria" : categoria.Trim();

    public static string RotuloModo(ModoPagamentoCesta modo) => modo switch
    {
        ModoPagamentoCesta.Cartao => Textos.Obter("Cesta.CartaoDeCredito"),
        ModoPagamentoCesta.Dividido => Textos.Obter("Cesta.Dividir"),
        _ => Textos.Obter("Cesta.Dinheiro")
    };

    public static ModoPagamentoCesta DefinirModo(decimal dinheiro, decimal cartao)
    {
        if (dinheiro > 0 && cartao > 0)
            return ModoPagamentoCesta.Dividido;
        if (cartao > 0)
            return ModoPagamentoCesta.Cartao;
        return ModoPagamentoCesta.Dinheiro;
    }

    public static string? ValidarItem(int produtoId, decimal preco)
    {
        if (produtoId <= 0)
            return Textos.Obter("Cesta.SelecioneOProduto");

        if (preco <= 0)
            return Textos.Obter("Erro.InformePrecoItem");

        return null;
    }

    public static void AcrescentarOuAtualizar(IList<ItemCompraCestaFormModel> itens, int produtoId, decimal preco)
    {
        var erro = ValidarItem(produtoId, preco);
        if (erro is not null)
            throw new InvalidOperationException(erro);

        var existente = itens.FirstOrDefault(i => i.ProdutoCestaId == produtoId && string.IsNullOrEmpty(i.ProdutoNovoChave));
        if (existente is null)
        {
            itens.Add(new ItemCompraCestaFormModel { ProdutoCestaId = produtoId, Preco = preco });
            return;
        }

        existente.Preco = preco;
    }

    public static void AplicarEdicao(
        IList<ItemCompraCestaFormModel> itens,
        ItemCompraCestaFormModel atual,
        int produtoId,
        decimal preco,
        string? nomePendente = null)
    {
        if (!string.IsNullOrEmpty(atual.ProdutoNovoChave)
            && (produtoId <= 0 || produtoId == atual.ProdutoCestaId))
        {
            if (preco <= 0)
                throw new InvalidOperationException(Textos.Obter("Erro.InformePrecoItem"));

            atual.Preco = preco;
            if (!string.IsNullOrWhiteSpace(nomePendente))
                atual.NomePendente = nomePendente.Trim();
            return;
        }

        var erro = ValidarItem(produtoId, preco);
        if (erro is not null)
            throw new InvalidOperationException(erro);

        var outro = itens.FirstOrDefault(i =>
            !ReferenceEquals(i, atual) && i.ProdutoCestaId == produtoId && string.IsNullOrEmpty(i.ProdutoNovoChave));
        if (outro is not null)
        {
            outro.Preco = preco;
            itens.Remove(atual);
            return;
        }

        atual.ProdutoCestaId = produtoId;
        atual.ProdutoNovoChave = null;
        atual.NomePendente = null;
        atual.CategoriaPendente = null;
        atual.Preco = preco;
    }

    public static string? Validar(
        int localId,
        DateTime? data,
        IReadOnlyList<ItemCompraCestaFormModel> itens,
        bool usarBeneficio,
        int cartaoBeneficioId,
        decimal beneficio,
        decimal saldoBeneficio,
        decimal dinheiroEfetivo,
        decimal cartaoEfetivo,
        decimal saldo,
        decimal total,
        int cartaoCreditoId)
    {
        if (localId <= 0)
            return Textos.Obter("Erro.SelecioneLocalCompra");
        if (data is null)
            return Textos.Obter("Erro.InformeDataCompra");
        if (itens.Count == 0)
            return Textos.Obter("Erro.IncluaProduto");
        if (itens.Any(l => l.Preco <= 0))
            return Textos.Obter("Erro.ItemPrecoPositivo");
        if (usarBeneficio && cartaoBeneficioId <= 0)
            return Textos.Obter("Erro.SelecioneCartaoBeneficio");
        if (usarBeneficio && beneficio <= 0)
            return Textos.Obter("Erro.InformeValorBeneficio");
        if (usarBeneficio && CestaDespesaRegras.Dinheiro(beneficio) > CestaDespesaRegras.Dinheiro(total))
            return Textos.Obter("Erro.BeneficioMaiorQueTotal");
        if (usarBeneficio && CestaDespesaRegras.Dinheiro(beneficio) > saldoBeneficio)
            return Textos.Obter("Erro.SaldoBeneficioInsuficiente", saldoBeneficio.ToString("C", CulturaMoeda.Atual));
        if (dinheiroEfetivo < 0 || cartaoEfetivo < 0)
            return Textos.Obter("Erro.DinheiroPassaSaldo");
        if (dinheiroEfetivo + cartaoEfetivo != saldo)
            return Textos.Obter("Erro.PagamentoSomaSaldo");
        if (cartaoEfetivo > 0 && cartaoCreditoId <= 0)
            return Textos.Obter("Erro.SelecioneCartaoCredito");
        return null;
    }

    public static IReadOnlyList<T> EmDestaque<T>(IReadOnlyList<T> todas, Func<T, bool> selecionada, int limite = ProdutosEmDestaque)
        where T : class
    {
        if (limite < 1)
            limite = 1;

        var destaque = todas.Take(limite).ToList();
        var escolhida = todas.FirstOrDefault(selecionada);
        if (escolhida is not null && !destaque.Any(selecionada))
            destaque.Add(escolhida);

        return destaque;
    }
}
