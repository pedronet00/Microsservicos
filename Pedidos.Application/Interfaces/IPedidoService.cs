using Pedidos.Application.DTOs;
using Pedidos.Application.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Application.Interfaces;

public interface IPedidoService
{
    Task<PedidoViewModel?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<PedidoViewModel>> GetAllAsync();

    Task<PedidoViewModel> AddAsync(PedidoDTO dto);
    Task<PedidoViewModel?> UpdateAsync(Guid id, PedidoDTO dto);
    Task<bool> DeleteAsync(Guid id);
}
