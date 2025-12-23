using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models;

/// <summary>
/// Representa um item dentro de um pedido
/// </summary>
public class PedidoItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PedidoId { get; set; }

    [Required]
    public int ProdutoId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
    public int Quantidade { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecoUnitario { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    // Navegação: Item pertence a um Pedido
    [ForeignKey(nameof(PedidoId))]
    public virtual Pedido Pedido { get; set; } = null!;

    // Navegação: Item referencia um Produto
    [ForeignKey(nameof(ProdutoId))]
    public virtual Produto Produto { get; set; } = null!;
}
