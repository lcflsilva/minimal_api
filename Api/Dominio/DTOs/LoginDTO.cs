
namespace MinimalApi.DTOs;

/// <summary>
/// DTO (Data Transfer Object) específico para operações de login.
/// Esta classe é usada para receber as credenciais do usuário
/// durante o processo de autenticação na API.
/// </summary>
public class LoginDTO
{
    /// <summary>
    /// Email do administrador usado para login.
    /// Deve corresponder a um email válido cadastrado no sistema.
    /// </summary>
    public string Email { get;set; } = default!;

    /// <summary>
    /// Senha do administrador para autenticação.
    /// A senha é validada contra o hash armazenado no banco de dados.
    /// </summary>
    public string Senha { get;set; } = default!;
}