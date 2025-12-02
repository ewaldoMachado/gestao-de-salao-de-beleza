using System.Reflection;
using Api.Dominio.Entidades;
using Api.Dominio.Servicos;
using Api.Infraestrutura.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Test.Domain.Servicos
{
    [TestClass]
    public class FuncionarioServicoTeste
    {
        private DbContexto CriarContextoDeTeste()
        {
            var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var path = Path.GetFullPath(Path.Combine(assemblyPath ?? "", "..", "..", ".."));

            var builder = new ConfigurationBuilder()
                .SetBasePath(path ?? Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            return new DbContexto(configuration);
        }

        [TestMethod]
        public void TestandoSalvarFuncionario()
        {
            // Arrange
            var context = CriarContextoDeTeste();
            context.Database.ExecuteSqlRaw("TRUNCATE TABLE Funcionarios");

            var funcionario = new Funcionario();
            funcionario.Nome = "Nome Teste";
            funcionario.Email = "teste@teste.com";
            funcionario.Senha = "teste";
            funcionario.Perfil = "Adm";

            var funcionarioServico = new FuncionarioServico(context);

            // Act
            funcionarioServico.Incluir(funcionario);

            // Assert
            Assert.AreEqual(1, funcionarioServico.Todos(1).Count());
        }

        [TestMethod]
        public void TestandoBuscaPorId()
        {
            // Arrange
            var context = CriarContextoDeTeste();
            context.Database.ExecuteSqlRaw("TRUNCATE TABLE Funcionarios");

            var funcionario = new Funcionario();
            funcionario.Email = "teste@teste.com";
            funcionario.Senha = "teste";
            funcionario.Perfil = "Adm";

            var funcionarioServico = new FuncionarioServico(context);

            // Act
            funcionarioServico.Incluir(funcionario);
            var funcDoBanco = funcionarioServico.BuscaPorId(funcionario.Id);

            // Assert
            Assert.AreEqual(1, funcDoBanco?.Id);
        }
    }
}