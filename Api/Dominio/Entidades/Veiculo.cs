using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinimalApi.Dominio.Entidades;

/// <summary>
/// Representa um veículo no sistema.
/// Esta classe é uma entidade que será mapeada para uma tabela no banco de dados.
/// Armazena informações básicas sobre os veículos cadastrados.
/// </summary>
public class Veiculo
{
    /// <summary>
    /// Identificador único do veículo.
    /// [Key] marca esta propriedade como chave primária.
    /// [DatabaseGenerated] indica que o ID será gerado automaticamente pelo banco de dados.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get;set; } = default!;

    /// <summary>
    /// Nome ou modelo do veículo.
    /// [Required] indica que este campo é obrigatório.
    /// [StringLength] limita o tamanho máximo do nome a 150 caracteres.
    /// Exemplo: "Gol", "Civic", "Corolla"
    /// </summary>
    [Required]
    [StringLength(150)]
    public string Nome { get;set; } = default!;

    /// <summary>
    /// Marca ou fabricante do veículo.
    /// [Required] indica que este campo é obrigatório.
    /// [StringLength] limita o tamanho máximo da marca a 100 caracteres.
    /// Exemplo: "Volkswagen", "Honda", "Toyota"
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Marca { get;set; } = default!;

    /// <summary>
    /// Ano de fabricação do veículo.
    /// [Required] indica que este campo é obrigatório.
    /// Deve ser um número inteiro representando o ano.
    /// Exemplo: 2020, 2021, 2022
    /// </summary>
    [Required]
    public int Ano { get;set; } = default!;
}