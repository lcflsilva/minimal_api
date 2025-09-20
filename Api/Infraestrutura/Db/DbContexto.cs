using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.Entidades;

namespace MinimalApi.Infraestrutura.Db;

/// <summary>
/// Contexto do banco de dados que herda de DbContext do Entity Framework Core.
/// Esta classe é responsável por mapear as entidades para tabelas no banco de dados
/// e gerenciar as operações de persistência.
/// </summary>
public class DbContexto : DbContext
{
    private readonly IConfiguration _configuracaoAppSettings;

    /// <summary>
    /// Construtor que recebe as configurações do aplicativo via injeção de dependência.
    /// Usado para acessar a string de conexão com o banco de dados.
    /// </summary>
    /// <param name="configuracaoAppSettings">Configurações da aplicação</param>
    public DbContexto(IConfiguration configuracaoAppSettings)
    {
        _configuracaoAppSettings = configuracaoAppSettings;
    }

    /// <summary>
    /// DbSet representando a tabela de Administradores no banco de dados.
    /// Permite realizar operações CRUD na tabela de administradores.
    /// </summary>
    public DbSet<Administrador> Administradores { get; set; } = default!;

    /// <summary>
    /// DbSet representando a tabela de Veículos no banco de dados.
    /// Permite realizar operações CRUD na tabela de veículos.
    /// </summary>
    public DbSet<Veiculo> Veiculos { get; set; } = default!;

    /// <summary>
    /// Método chamado durante a criação do modelo do banco de dados.
    /// Configura o seed inicial dos dados, criando um administrador padrão.
    /// </summary>
    /// <param name="modelBuilder">Builder usado para configurar o modelo</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configura dados iniciais (seed) para a tabela de Administradores
        modelBuilder.Entity<Administrador>().HasData(
            new Administrador {
                Id = 1,
                Email = "administrador@teste.com",
                Senha = "123456",
                Perfil = "Adm"
             }
        );
    }

    /// <summary>
    /// Método chamado durante a configuração do contexto.
    /// Configura a conexão com o banco de dados MySQL usando a string de conexão
    /// definida no arquivo de configuração.
    /// </summary>
    /// <param name="optionsBuilder">Builder usado para configurar as opções do contexto</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Configura a conexão com o MySQL apenas se não estiver já configurada
        if(!optionsBuilder.IsConfigured)
        {
            var stringConexao = _configuracaoAppSettings.GetConnectionString("MySql")?.ToString();
            if(!string.IsNullOrEmpty(stringConexao))
            {
                optionsBuilder.UseMySql(
                    stringConexao,
                    ServerVersion.AutoDetect(stringConexao)
                );
            }
        }
    }
}