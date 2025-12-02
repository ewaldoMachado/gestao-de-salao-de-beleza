namespace Api.Dominio.DTOs
{
    public class FuncionarioDTO
    {
        public string Nome { get; set; } = default!;
        public string  Email { get; set; } = default!;
        public string  Senha { get; set; } = default!;
        public string Perfil { get; set; } = default!;
    
    }
}