namespace Pedidos.Application.DTOs;

public class PedidoDTO
{
    public ICollection<PedidoItemDTO> Itens { get; set; } = new List<PedidoItemDTO>();
}
