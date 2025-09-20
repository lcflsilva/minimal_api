using MinimalApi.Dominio.Entidades;
using MinimalApi.DTOs;
using MinimalApi.Infraestrutura.Db;
using MinimalApi.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MinimalApi.Dominio.Servicos;

/// <summary>
/// Serviço responsável por gerenciar todas as operações relacionadas aos Veículos.
/// Implementa a interface IVeiculoServico e fornece a lógica de negócio
/// para o CRUD (Create, Read, Update, Delete) de veículos no sistema.
/// </summary>
public class VeiculoServico : IVeiculoServico
{
    private readonly DbContexto _contexto;

    /// <summary>
    /// Construtor que recebe o contexto do banco de dados via injeção de dependência.
    /// </summary>
    /// <param name="contexto">Instância do contexto do Entity Framework</param>
    public VeiculoServico(DbContexto contexto)
    {
        _contexto = contexto;
    }

    /// <summary>
    /// Remove um veículo do sistema.
    /// </summary>
    /// <param name="veiculo">Veículo a ser removido</param>
    public void Apagar(Veiculo veiculo)
    {
        _contexto.Veiculos.Remove(veiculo);
        _contexto.SaveChanges();
    }

    /// <summary>
    /// Atualiza os dados de um veículo existente.
    /// </summary>
    /// <param name="veiculo">Veículo com os dados atualizados</param>
    public void Atualizar(Veiculo veiculo)
    {
        _contexto.Veiculos.Update(veiculo);
        _contexto.SaveChanges();
    }

    /// <summary>
    /// Busca um veículo específico pelo seu ID.
    /// </summary>
    /// <param name="id">ID do veículo a ser buscado</param>
    /// <returns>O veículo encontrado ou null se não existir</returns>
    public Veiculo? BuscaPorId(int id)
    {
        return _contexto.Veiculos.Where(v => v.Id == id).FirstOrDefault();
    }

    /// <summary>
    /// Inclui um novo veículo no sistema.
    /// </summary>
    /// <param name="veiculo">Dados do veículo a ser incluído</param>
    public void Incluir(Veiculo veiculo)
    {
        _contexto.Veiculos.Add(veiculo);
        _contexto.SaveChanges();
    }

    /// <summary>
    /// Retorna todos os veículos do sistema com suporte à paginação e filtros.
    /// </summary>
    /// <param name="pagina">Número da página desejada (opcional, padrão 1)</param>
    /// <param name="nome">Filtro pelo nome do veículo (opcional)</param>
    /// <param name="marca">Filtro pela marca do veículo (opcional)</param>
    /// <returns>Lista de veículos que atendem aos critérios de busca</returns>
    public List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null)
    {
        var query = _contexto.Veiculos.AsQueryable();
        if(!string.IsNullOrEmpty(nome))
        {
            query = query.Where(v => EF.Functions.Like(v.Nome.ToLower(), $"%{nome}%"));
        }

        int itensPorPagina = 10;

        if(pagina != null)
            query = query.Skip(((int)pagina - 1) * itensPorPagina).Take(itensPorPagina);

        return query.ToList();
    }
}