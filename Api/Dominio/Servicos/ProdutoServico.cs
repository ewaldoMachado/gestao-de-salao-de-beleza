using Api.Dominio.Entidades;
using Api.Dominio.Interfaces;
using Api.Infraestrutura.Db;

namespace Api.Dominio.Servicos
{
    public class ProdutoServico : IProdutoServico
    {
        private readonly DbContexto _contexto;
        public ProdutoServico(DbContexto contexto)
        {
            _contexto = contexto;
        }

        public Produto? BuscaPorId(int id)
        {
            return _contexto.Produtos.Where(p => p.Id == id).FirstOrDefault();
        }

        public void Incluir(Produto produto)
        {
            _contexto.Produtos.Add(produto);
            _contexto.SaveChanges();

        }

        public void Apagar(Produto produto)
        {
            _contexto.Produtos.Remove(produto);
            _contexto.SaveChanges();
        }

        public void Atualizar(Produto produto)
        {
            _contexto.Produtos.Update(produto);
            _contexto.SaveChanges();
        }

        public List<Produto> Todos(int? pagina)
        {
            var query = _contexto.Produtos.AsQueryable();

            int itensPorPagina = 10;

            if (pagina != null)
                query = query.Skip(((int)pagina - 1) * itensPorPagina).Take(itensPorPagina);

            return query.ToList();
        }
    }
}