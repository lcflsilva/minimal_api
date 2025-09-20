
using MinimalApi.Dominio.Enuns;

namespace MinimalApi.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para transferência de dados do Administrador.
/// Esta classe é usada para receber dados de criação ou atualização de administradores
/// através da API, sem expor a entidade completa do domínio.
/// </summary>
public class AdministradorDTO
{
    /// <summary>
    /// Email do administrador para acesso ao sistema.
    /// Este campo é usado tanto para identificação quanto para login.
    /// </summary>
    public string Email { get;set; } = default!;

    /// <summary>
    /// Senha do administrador para autenticação.
    /// A senha deve ser enviada em texto puro e será hasheada pelo serviço.
    /// </summary>
    public string Senha { get;set; } = default!;

    /// <summary>
    /// Perfil de acesso do administrador.
    /// Define as permissões que o administrador terá no sistema.
    /// É nullable pois pode não ser necessário em todas as operações.
    /// </summary>
    public Perfil? Perfil { get;set; } = default!;
}