namespace OrcaFacil.Core.Tutorial;

/// <summary>
/// Um passo do tour. <paramref name="Alvo"/> é o valor de <c>data-tour</c>;
/// vazio mostra o cartão no centro, sem recorte. <paramref name="AbreMenu"/>
/// pede o menu lateral aberto antes de medir o alvo.
/// </summary>
public sealed record TutorialPasso(string Alvo, string ChaveTitulo, string ChaveTexto, bool AbreMenu = false);
