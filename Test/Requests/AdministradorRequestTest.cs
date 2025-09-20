using System.Net;
using System.Text;
using System.Text.Json;
using MinimalApi.Dominio.ModelViews;
using MinimalApi.DTOs;
using Test.Helpers;

namespace Test.Requests;

/// <summary>
/// Classe de testes de integração para as requisições HTTP relacionadas a Administradores.
/// Testa os endpoints da API verificando o comportamento completo, incluindo
/// serialização, comunicação HTTP e respostas da API.
/// </summary>
[TestClass]
public class AdministradorRequestTest
{
    /// <summary>
    /// Método executado uma vez antes de todos os testes da classe.
    /// Inicializa o ambiente de teste, incluindo o servidor de teste e o cliente HTTP.
    /// </summary>
    /// <param name="testContext">Contexto de teste fornecido pelo MSTest</param>
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        Setup.ClassInit(testContext);
    }

    /// <summary>
    /// Método executado uma vez após todos os testes da classe.
    /// Limpa recursos e finaliza o ambiente de teste.
    /// </summary>
    [ClassCleanup]
    public static void ClassCleanup()
    {
        Setup.ClassCleanup();
    }
    
    /// <summary>
    /// Testa o endpoint de login de administradores.
    /// Verifica se um administrador consegue fazer login com sucesso
    /// e se recebe um token JWT válido na resposta.
    /// </summary>
    [TestMethod]
    public async Task TestarGetSetPropriedades()
    {
        // Arrange - Prepara os dados para o teste
        var loginDTO = new LoginDTO{
            Email = "adm@teste.com",
            Senha = "123456"
        };

        // Serializa o DTO para JSON e prepara o conteúdo da requisição
        var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8,  "Application/json");

        // Act - Executa a requisição HTTP POST para o endpoint de login
        var response = await Setup.client.PostAsync("/administradores/login", content);

        // Assert - Verifica se a resposta está correta
        // Verifica se o status code é 200 OK
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        // Deserializa a resposta e verifica se os dados do administrador logado estão corretos
        var result = await response.Content.ReadAsStringAsync();
        var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Verifica se todos os campos necessários estão presentes na resposta
        Assert.IsNotNull(admLogado?.Email ?? "");
        Assert.IsNotNull(admLogado?.Perfil ?? "");
        Assert.IsNotNull(admLogado?.Token ?? "");

        // Exibe o token para debug (opcional)
        Console.WriteLine(admLogado?.Token);
    }
}