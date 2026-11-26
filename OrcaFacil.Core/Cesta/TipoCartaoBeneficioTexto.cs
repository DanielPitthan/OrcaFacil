using OrcaFacil.Core.Enums;
using OrcaFacil.Core.Idioma;

namespace OrcaFacil.Core.Cesta;

public static class TipoCartaoBeneficioTexto
{
    public static string Rotulo(this TipoCartaoBeneficio tipo) => tipo switch
    {
        TipoCartaoBeneficio.ValeAlimentacao => Textos.Obter("Cesta.ValeAlimentacao"),
        TipoCartaoBeneficio.ValeRefeicao => Textos.Obter("Cesta.ValeRefeicao"),
        TipoCartaoBeneficio.Outro => Textos.Obter("Cesta.OutroBeneficio"),
        _ => tipo.ToString()
    };
}
