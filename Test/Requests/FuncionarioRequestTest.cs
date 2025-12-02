using System.Net;
using System.Text;
using System.Text.Json;
using Api.Dominio.DTOs;
using Api.Dominio.ModelViews;
using Test.Helpers;

namespace Test.Requests;

[TestClass]
public class FuncionarioRequestTest
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        Setup.ClassInit(testContext);
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        Setup.ClassCleanup();
    }
    
    [TestMethod]
    public async Task TestarGetSetPropriedades()
    {
        // Arrange
        var loginDTO = new LoginDTO{
            Email = "adm@teste.com",
            Senha = "123456"
        };

        var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8,  "Application/json");

        // Act
        var response = await Setup.client.PostAsync("/Funcionarioes/login", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadAsStringAsync();
        var funcionarioLogado = JsonSerializer.Deserialize<FuncionarioLogado>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(funcionarioLogado?.Email ?? "");
        Assert.IsNotNull(funcionarioLogado?.Perfil ?? "");
        Assert.IsNotNull(funcionarioLogado?.Token ?? "");

        Console.WriteLine(funcionarioLogado?.Token);
    }
}