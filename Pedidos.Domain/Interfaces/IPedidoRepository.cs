using Pedidos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Domain.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Pedido>> GetAllAsync();

    Task AddAsync(Pedido pedido);
    Task UpdateAsync(Pedido pedido);
    Task DeleteAsync(Guid id);
}
