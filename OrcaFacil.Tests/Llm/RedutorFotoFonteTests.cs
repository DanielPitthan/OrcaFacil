using OrcaFacil.Core.Idioma;

namespace OrcaFacil.Tests.Llm;

public class RedutorFotoFonteTests
{
    [Fact]
    public void Android_AmostraAntesDoTeto_DescartaBitmap_EUsaGlobal()
    {
        var fonte = File.ReadAllText(Path.Combine(
            EncontrarRaiz(),
            "OrcaFacil",
            "Platforms",
            "Android",
            "Fotos",
            "RedutorFotoAndroid.cs"));

        Assert.Contains("PreparoFotoComprovante.CalcularAmostra", fonte, StringComparison.Ordinal);
        Assert.Contains("InSampleSize = amostra", fonte, StringComparison.Ordinal);
        var bounds = fonte.IndexOf("InJustDecodeBounds = true", StringComparison.Ordinal);
        var amostra = fonte.IndexOf("InSampleSize = amostra", StringComparison.Ordinal);
        Assert.True(bounds >= 0 && bounds < amostra);
        Assert.Contains("Recycle()", fonte, StringComparison.Ordinal);
        Assert.Contains("global::Android.", fonte, StringComparison.Ordinal);
        Assert.Contains("global::Android.Graphics.BitmapFactory", fonte, StringComparison.Ordinal);
        Assert.Contains("CompressFormat.Jpeg", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("ImageSharp", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("Magick", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("LogWarning", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("LogInformation", fonte, StringComparison.Ordinal);
        Assert.Contains("OrientacaoExif.Rotate90", fonte, StringComparison.Ordinal);
        Assert.Contains("OrientacaoExif.Rotate270", fonte, StringComparison.Ordinal);
        Assert.Contains("OrientacaoExif.FlipHorizontal", fonte, StringComparison.Ordinal);
        Assert.Contains("OrientacaoExif.Transverse", fonte, StringComparison.Ordinal);
        Assert.Equal(1, Contar(fonte, "LerOrientacao(bytes)"));
        Assert.DoesNotContain("DecoderJaTrocouLados", fonte, StringComparison.Ordinal);

        var aplicar = ExtrairBloco(fonte, "Matriz) Aplicar(");
        Assert.Contains("OrientacaoExif.OrientacaoAAplicar(", aplicar, StringComparison.Ordinal);
        Assert.Contains("OrientacaoExif.DecoderJaAplicou(", aplicar, StringComparison.Ordinal);
        Assert.Contains("larguraBruta", aplicar, StringComparison.Ordinal);
        Assert.Contains("alturaBruta", aplicar, StringComparison.Ordinal);
        Assert.Contains("origem.Width", aplicar, StringComparison.Ordinal);
        Assert.Contains("origem.Height", aplicar, StringComparison.Ordinal);
        Assert.DoesNotContain("LerOrientacao", aplicar, StringComparison.Ordinal);
        Assert.DoesNotContain("larguraBruta, alturaBruta, larguraBruta, alturaBruta", aplicar, StringComparison.Ordinal);
    }

    [Fact]
    public void Servico_MantemFotoPath_EApagaTemporarioNoFinally()
    {
        var fonte = File.ReadAllText(Path.Combine(EncontrarRaiz(), "OrcaFacil", "Services", "FotoPerfilService.cs"));

        Assert.Contains("using OrcaFacil.Core.Armazenamento;", fonte, StringComparison.Ordinal);
        Assert.Contains("FotoPath.CaminhoDentroDaPasta(PastaFotos, valor)", fonte, StringComparison.Ordinal);
        Assert.Contains("return Path.GetFileName(destino);", fonte, StringComparison.Ordinal);
        Assert.Contains("FileSystem.AppDataDirectory, \"perfil\"", fonte, StringComparison.Ordinal);
        Assert.Contains("foto-{DateTime.Now:yyyyMMddHHmmss}.jpg", fonte, StringComparison.Ordinal);
        Assert.Contains("private const float LadoMaximo = 512f;", fonte, StringComparison.Ordinal);
        foreach (var assinatura in new[]
        {
            "Task<string?> TirarSelfieAsync()",
            "Task<string?> EscolherDaGaleriaAsync()",
            "Task<FotoComprovantePronta> PrepararComprovanteAsync(",
            "Task<string> SalvarAsync("
        })
        {
            var metodo = ExtrairBloco(fonte, assinatura);
            var finalmente = ExtrairFinally(metodo);
            Assert.Contains("ApagarTemporarioDoFluxo(", finalmente, StringComparison.Ordinal);
            Assert.DoesNotContain("ApagarTemporarioDoFluxo(", TrechoAntesDoFinally(metodo), StringComparison.Ordinal);
            Assert.DoesNotContain("LimpezaFotoTemporaria.ListarRemocao", TrechoAntesDoFinally(metodo), StringComparison.Ordinal);
        }

        var limpeza = ExtrairBloco(fonte, "void ApagarTemporarioDoFluxo(");
        Assert.Contains("LimpezaFotoTemporaria.ListarRemocao", limpeza, StringComparison.Ordinal);
        Assert.DoesNotContain("SearchOption.AllDirectories", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("FotografarCaches", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("ApagarNovidades", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("<<<<<<<", fonte, StringComparison.Ordinal);
        Assert.Equal(1, fonte.Split('\n').Count(linha => linha.Contains("LogWarning", StringComparison.Ordinal)));
        Assert.Contains("EscolherMediaType(bytes, arquivo.FileName)", fonte, StringComparison.Ordinal);
        Assert.Contains("CodificarGraphicsAsync(", fonte, StringComparison.Ordinal);
        Assert.Contains("ImageFormat.Jpeg", fonte, StringComparison.Ordinal);
        Assert.Contains("TetoBytesAntesDoDecode", fonte, StringComparison.Ordinal);
        Assert.Contains("CabeAntesDoDecode", fonte, StringComparison.Ordinal);
        Assert.Contains("FotoComprovantePronta.AcimaDoTetoBruto()", fonte, StringComparison.Ordinal);

        var copiar = ExtrairBloco(fonte, "Task<byte[]> CopiarAsync(");
        Assert.DoesNotContain("EscolherMediaType(", copiar, StringComparison.Ordinal);
        Assert.Contains("var buffer", copiar, StringComparison.Ordinal);
        Assert.Contains("TetoBytesAntesDoDecode", copiar, StringComparison.Ordinal);
        // A mensagem do teto do perfil vem do catálogo e é distinta da do fluxo de leitura.
        Assert.Contains("Foto.AcimaDoTeto", fonte, StringComparison.Ordinal);
        Assert.Contains("Escolha outra.", Textos.Obter("Foto.AcimaDoTeto", 20), StringComparison.Ordinal);
        Assert.DoesNotContain("TextoFotoAcimaDoTeto", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("Leitura.FotoAcimaDoTeto", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("A leitura não foi enviada.", fonte, StringComparison.Ordinal);
        Assert.Contains("FotoComprovantePronta.FormatoNaoConvertido()", fonte, StringComparison.Ordinal);
        Assert.Contains("EscolherMediaType(jpeg) is null", fonte, StringComparison.Ordinal);
        Assert.Equal(1, Contar(fonte, "LerOrientacao(origem)"));
        Assert.DoesNotContain("DecoderJaTrocouLados", fonte, StringComparison.Ordinal);

        var orientar = ExtrairBloco(fonte, "Quadro Orientar(");
        Assert.Contains(
            "OrientacaoExif.OrientacaoAAplicar(orientacao, OrientacaoExif.DecoderAplicaExif)",
            orientar,
            StringComparison.Ordinal);
        Assert.DoesNotContain("LerOrientacao", orientar, StringComparison.Ordinal);
        Assert.DoesNotContain("imagem.Width", orientar, StringComparison.Ordinal);
        Assert.DoesNotContain("imagem.Height", orientar, StringComparison.Ordinal);
    }

    private static int Contar(string texto, string trecho)
    {
        var total = 0;
        var indice = 0;
        while (true)
        {
            indice = texto.IndexOf(trecho, indice, StringComparison.Ordinal);
            if (indice < 0)
                return total;

            total++;
            indice += trecho.Length;
        }
    }

    private static string TrechoAntesDoFinally(string metodo)
    {
        var indice = metodo.IndexOf("finally", StringComparison.Ordinal);
        Assert.True(indice > 0);
        return metodo[..indice];
    }

    private static string ExtrairFinally(string metodo)
    {
        var indice = metodo.IndexOf("finally", StringComparison.Ordinal);
        Assert.True(indice >= 0);
        return ExtrairChaves(metodo, metodo.IndexOf('{', indice));
    }

    private static string ExtrairBloco(string fonte, string assinatura)
    {
        var indice = fonte.IndexOf(assinatura, StringComparison.Ordinal);
        Assert.True(indice >= 0, assinatura);
        return ExtrairChaves(fonte, fonte.IndexOf('{', indice));
    }

    private static string ExtrairChaves(string fonte, int abre)
    {
        var profundidade = 0;
        for (var i = abre; i < fonte.Length; i++)
        {
            if (fonte[i] == '{')
                profundidade++;
            else if (fonte[i] == '}')
            {
                profundidade--;
                if (profundidade == 0)
                    return fonte[abre..(i + 1)];
            }
        }

        throw new InvalidOperationException("Bloco sem fechamento.");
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
