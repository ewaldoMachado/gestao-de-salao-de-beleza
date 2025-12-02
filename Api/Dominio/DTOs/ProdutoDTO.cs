namespace Api.Dominio.DTOs
{
    public class ProdutoDTO
    {
        public string Nome { get; set; } = default!;
        public string Marca { get; set; } = default!;
        public string Descricao { get; set; } = default!;
        public decimal Preco { get; set; } = default!;
        // public string PrecoFormatado { get; set; } = default!;
    }
}