using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinimalApi.Dominio.Entidades;

/// <summary>
/// Representa um administrador no sistema.
/// Esta classe é uma entidade que será mapeada para uma tabela no banco de dados.
/// </summary>
public class Administrador
{
    /// <summary>
    /// Identificador único do administrador.
    /// [Key] marca esta propriedade como chave primária.
    /// [DatabaseGenerated] indica que o ID será gerado automaticamente pelo banco de dados.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get;set; } = default!;

    /// <summary>
    /// Email do administrador, usado para login no sistema.
    /// [Required] indica que este campo é obrigatório.
    /// [StringLength] limita o tamanho máximo do email a 255 caracteres.
    /// </summary>
    [Required]
    [StringLength(255)]
    public string Email { get;set; } = default!;

    /// <summary>
    /// Senha do administrador para autenticação.
    /// [Required] indica que este campo é obrigatório.
    /// [StringLength] limita o tamanho máximo da senha a 50 caracteres.
    /// A senha deve ser armazenada de forma segura (hash).
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Senha { get;set; } = default!;

    /// <summary>
    /// Perfil do administrador que define suas permissões no sistema.
    /// [Required] indica que este campo é obrigatório.
    /// [StringLength] limita o tamanho máximo do perfil a 10 caracteres.
    /// Os valores possíveis são definidos no enum Perfil.
    /// </summary>
    [Required]
    [StringLength(10)]
    public string Perfil { get;set; } = default!;
}