namespace Pedidos.Application.ViewModels;

public class PedidoViewModel
{
    public Guid Id { get; set; }
    public DateTime DataCriacao { get; set; }
    public decimal ValorTotal { get; set; }

    public ICollection<PedidoItemViewModel> Itens { get; set; } = new List<PedidoItemViewModel>();
}
