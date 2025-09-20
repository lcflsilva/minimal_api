using MinimalApi.Dominio.Entidades;

namespace Test.Domain.Entidades;

/// <summary>
/// Classe de testes unitários para a entidade Administrador.
/// Valida o comportamento básico da classe de domínio.
/// </summary>
[TestClass]
public class AdministradorTest
{
    /// <summary>
    /// Testa os getters e setters das propriedades da classe Administrador.
    /// Verifica se os valores são corretamente atribuídos e recuperados.
    /// Utiliza o padrão AAA (Arrange, Act, Assert) para organização do teste.
    /// </summary>
    [TestMethod]
    public void TestarGetSetPropriedades()
    {
        // Arrange - Prepara o objeto para teste
        var adm = new Administrador();

        // Act - Executa as operações a serem testadas
        adm.Id = 1;
        adm.Email = "teste@teste.com";
        adm.Senha = "teste";
        adm.Perfil = "Adm";

        // Assert - Verifica se os resultados são os esperados
        Assert.AreEqual(1, adm.Id);
        Assert.AreEqual("teste@teste.com", adm.Email);
        Assert.AreEqual("teste", adm.Senha);
        Assert.AreEqual("Adm", adm.Perfil);
    }
}