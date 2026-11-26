namespace OrcaFacil.Services.Interfaces;

/// <summary>
/// Preferência <c>Config.Idioma</c> (pt-BR, en, es). Só a cultura de interface muda:
/// moeda e números ficam sempre em pt-BR. O evento <see cref="Alterado"/> avisa a
/// árvore Blazor para redesenhar; os textos são lidos no render, nunca guardados.
/// </summary>
public interface IIdiomaAppService
{
    /// <summary>Código ativo: preferência gravada, idioma do aparelho ou pt-BR.</summary>
    string Atual { get; }

    event Action? Alterado;

    /// <summary>Grava a preferência, aplica na cultura de interface e avisa os ouvintes.</summary>
    void Definir(string codigo);
}
