namespace OrcaFacil.Services.Interfaces;

/// <summary>
/// Preferência <c>Config.Moeda</c>: o símbolo exibido (R$, $, € ou outro).
/// O formato do número continua pt-BR (1.234,56); não há conversão de câmbio.
/// </summary>
public interface IMoedaAppService
{
    /// <summary>Símbolo ativo, já normalizado.</summary>
    string Atual { get; }

    event Action? Alterado;

    /// <summary>Grava o símbolo normalizado, aplica na cultura de moeda e avisa os ouvintes.</summary>
    void Definir(string simbolo);
}
