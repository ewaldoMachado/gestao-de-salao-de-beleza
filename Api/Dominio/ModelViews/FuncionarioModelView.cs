namespace Api.Dominio.ModelViews
{
    public class FuncionarioModelView
    {
        public int Id { get; set; } = default!;
        public string Nome { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Perfil { get; set; } = default!;
    }
}