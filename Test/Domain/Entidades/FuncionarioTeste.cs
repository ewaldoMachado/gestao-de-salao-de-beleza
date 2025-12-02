using Api.Dominio.Entidades;

namespace Test.Domain.Entidades;

[TestClass]
public class FuncionarioTest
{
    [TestMethod]
    public void TestarGetSetPropriedades()
    {
        // Arrange
        var funcionario = new Funcionario();

        // Act
        funcionario.Id = 1;
        funcionario.Email = "teste@teste.com";
        funcionario.Senha = "teste";
        funcionario.Perfil = "Adm";

        // Assert
        Assert.AreEqual(1, funcionario.Id);
        Assert.AreEqual("teste@teste.com", funcionario.Email);
        Assert.AreEqual("teste", funcionario.Senha);
        Assert.AreEqual("Adm", funcionario.Perfil);
    }
}