
namespace MinimalApi.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para operações com veículos.
/// Implementado como um record para garantir imutabilidade.
/// Esta classe é usada para transferir dados de veículos entre a API e os clientes.
/// </summary>
public record VeiculoDTO
{
    /// <summary>
    /// Nome ou modelo do veículo.
    /// Exemplo: "Gol", "Civic", "Corolla"
    /// </summary>
    public string Nome { get;set; } = default!;

    /// <summary>
    /// Marca ou fabricante do veículo.
    /// Exemplo: "Volkswagen", "Honda", "Toyota"
    /// </summary>
    public string Marca { get;set; } = default!;

    /// <summary>
    /// Ano de fabricação do veículo.
    /// Deve ser um número inteiro válido representando o ano.
    /// </summary>
    public int Ano { get;set; } = default!;
}