using Api.Dominio.DTOs;
using Api.Dominio.Entidades;

namespace Api.Dominio
{
    public interface IFuncionarioServico
    {
        Funcionario? Login(LoginDTO loginDTO);
        Funcionario Incluir(Funcionario funcionario);
        Funcionario? BuscaPorId(int id);
        List<Funcionario> Todos(int? pagina);
    }
}