using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models;

/// <summary>
/// Representa um produto no catálogo do e-commerce
/// </summary>
public class Produto
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Preço é obrigatório")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
    public decimal Preco { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Estoque não pode ser negativo")]
    public int Estoque { get; set; }

    [MaxLength(50)]
    public string? Categoria { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    // Relacionamento: Um produto pode estar em vários itens de pedidos
    public virtual ICollection<PedidoItem> PedidoItens { get; set; } = new List<PedidoItem>();
}
