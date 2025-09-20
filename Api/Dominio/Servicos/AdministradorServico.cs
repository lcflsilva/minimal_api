using MinimalApi.Dominio.Entidades;
using MinimalApi.DTOs;
using MinimalApi.Infraestrutura.Db;
using MinimalApi.Dominio.Interfaces;

namespace MinimalApi.Dominio.Servicos;

/// <summary>
/// Serviço responsável por gerenciar todas as operações relacionadas aos Administradores.
/// Implementa a interface IAdministradorServico e fornece a lógica de negócio
/// para manipulação de administradores no sistema.
/// </summary>
public class AdministradorServico : IAdministradorServico
{
    private readonly DbContexto _contexto;

    /// <summary>
    /// Construtor que recebe o contexto do banco de dados via injeção de dependência.
    /// </summary>
    /// <param name="contexto">Instância do contexto do Entity Framework</param>
    public AdministradorServico(DbContexto contexto)
    {
        _contexto = contexto;
    }

    /// <summary>
    /// Busca um administrador específico pelo seu ID.
    /// </summary>
    /// <param name="id">ID do administrador a ser buscado</param>
    /// <returns>O administrador encontrado ou null se não existir</returns>
    public Administrador? BuscaPorId(int id)
    {
        return _contexto.Administradores.Where(v => v.Id == id).FirstOrDefault();
    }

    /// <summary>
    /// Inclui um novo administrador no sistema.
    /// </summary>
    /// <param name="administrador">Dados do administrador a ser incluído</param>
    /// <returns>O administrador criado com seu ID gerado</returns>
    public Administrador Incluir(Administrador administrador)
    {
        _contexto.Administradores.Add(administrador);
        _contexto.SaveChanges();

        return administrador;
    }

    /// <summary>
    /// Realiza o login de um administrador no sistema.
    /// Valida as credenciais (email e senha) fornecidas.
    /// </summary>
    /// <param name="loginDTO">DTO contendo as credenciais de login</param>
    /// <returns>O administrador autenticado ou null se as credenciais forem inválidas</returns>
    public Administrador? Login(LoginDTO loginDTO)
    {
        var adm = _contexto.Administradores.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
        return adm;
    }

    /// <summary>
    /// Retorna todos os administradores do sistema com suporte à paginação.
    /// </summary>
    /// <param name="pagina">Número da página desejada (opcional)</param>
    /// <returns>Lista de administradores da página solicitada</returns>
    public List<Administrador> Todos(int? pagina)
    {
        var query = _contexto.Administradores.AsQueryable();

        int itensPorPagina = 10;

        if(pagina != null)
            query = query.Skip(((int)pagina - 1) * itensPorPagina).Take(itensPorPagina);

        return query.ToList();
    }
}