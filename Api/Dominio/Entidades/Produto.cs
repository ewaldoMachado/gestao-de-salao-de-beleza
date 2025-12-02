using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Dominio.Entidades
{
    public class Produto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } = default!;
        [Required]
        [StringLength(255)]
        public string Nome { get; set; } = default!;
        [Required]
        [StringLength(255)]
        public string Marca { get; set; } = default!;
        [Required]
        [StringLength(255)]
        public string Descricao { get; set; } = default!;
        [Required]
        public decimal Preco { get; set; } = default!;
    }
}