using Api.Dominio;
using Api.Dominio.DTOs;
using Api.Dominio.Entidades;

namespace Test.Mocks;

public class FuncionarioServicoMock : IFuncionarioServico
{
    private static List<Funcionario> funcionarios = new List<Funcionario>(){
        new Funcionario{
            Id = 1,
            Email = "adm@teste.com",
            Senha = "123456",
            Perfil = "Adm"
        },
        new Funcionario{
            Id = 2,
            Email = "editor@teste.com",
            Senha = "123456",
            Perfil = "Editor"
        }
    };

    public Funcionario? BuscaPorId(int id)
    {
        return funcionarios.Find(a => a.Id == id);
    }

    public Funcionario Incluir(Funcionario funcionario)
    {
        funcionario.Id = funcionarios.Count() + 1;
        funcionarios.Add(funcionario);

        return funcionario;
    }

    public Funcionario? Login(LoginDTO loginDTO)
    {
        return funcionarios.Find(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha);
    }

    public List<Funcionario> Todos(int? pagina)
    {
        return funcionarios;
    }
}