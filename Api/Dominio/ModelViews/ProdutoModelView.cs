namespace Api.Dominio.ModelViews
{
    public class ProdutoModelView
    {
        public int Id { get; set; } = default!;
        public string Nome { get; set; } = default!;
        public string Marca { get; set; } = default!;
        public string Descricao { get; set; } = default!;
        public string Preco { get; set; } = default!;
    }
}
