using Api.Dominio.Entidades;

namespace Api.Dominio.Interfaces
{
    public interface IProdutoServico
    {
        Produto? BuscaPorId(int id);
        void Incluir(Produto produto);
        void Atualizar(Produto produto);
        void Apagar(Produto produto);
        List<Produto> Todos(int? pagina);

    }
}