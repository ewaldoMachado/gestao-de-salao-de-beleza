using Api.Dominio.DTOs;
using Api.Dominio.Entidades;
using Api.Infraestrutura.Db;

namespace Api.Dominio.Servicos
{
    public class FuncionarioServico : IFuncionarioServico
    {
        private readonly DbContexto _contexto;
        public FuncionarioServico(DbContexto contexto)
        {
            _contexto = contexto;
        }

        public Funcionario? BuscaPorId(int id)
        {
            return _contexto.Funcionarios.Where(v => v.Id == id).FirstOrDefault();
        }

        public Funcionario Incluir(Funcionario funcionario)
        {
            _contexto.Funcionarios.Add(funcionario);
            _contexto.SaveChanges();

            return funcionario; 
        }

        public Funcionario? Login(LoginDTO loginDTO)
        {
            var funcionario = _contexto.Funcionarios.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
            return funcionario;
        }

        public List<Funcionario> Todos(int? pagina)
        {
            var query = _contexto.Funcionarios.AsQueryable();

            int itensPorPagina = 10;

            if (pagina != null)
                query = query.Skip(((int)pagina - 1) * itensPorPagina).Take(itensPorPagina);

            return query.ToList();
        }
    }
        
}