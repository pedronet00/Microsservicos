namespace Pedidos.Application.ViewModels;

public class PedidoItemViewModel
{
    public int ProdutoId { get; set; }
    public string NomeProduto { get; set; } = null!;
    public decimal PrecoUnitario { get; set; }
    public int Quantidade { get; set; }
    public decimal Subtotal { get; set; }
}
