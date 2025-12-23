using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models;

/// <summary>
/// Representa um pedido realizado por um cliente
/// </summary>
public class Pedido
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ClienteId { get; set; }

    public DateTime DataPedido { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Pendente";

    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorTotal { get; set; }

    [MaxLength(300)]
    public string? Observacoes { get; set; }

    // Navegação: Pedido pertence a um Cliente
    [ForeignKey(nameof(ClienteId))]
    public virtual Cliente Cliente { get; set; } = null!;

    // Relacionamento: Um pedido tem vários itens
    public virtual ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
}

/// <summary>
/// Status válidos para um pedido
/// </summary>
public static class PedidoStatus
{
    public const string Pendente = "Pendente";
    public const string Confirmado = "Confirmado";
    public const string EmSeparacao = "Em Separação";
    public const string Enviado = "Enviado";
    public const string Entregue = "Entregue";
    public const string Cancelado = "Cancelado";

    public static readonly string[] TodosStatus = 
    {
        Pendente, Confirmado, EmSeparacao, Enviado, Entregue, Cancelado
    };

    public static bool EhValido(string status)
    {
        return TodosStatus.Contains(status);
    }
}
