using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Domain.Entities;

public class Pedido
{
    public Guid Id { get; set; }
    public DateTime DataCriacao { get; set; }
    public decimal ValorTotal { get; set; }

    public ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
}
