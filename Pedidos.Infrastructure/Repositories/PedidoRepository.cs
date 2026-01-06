using Microsoft.EntityFrameworkCore;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Interfaces;
using Pedidos.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;

    public PedidoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Pedido?> GetByIdAsync(Guid id)
    {
        return await _context.Pedido
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Pedido>> GetAllAsync()
    {
        return await _context.Pedido
            .Include(p => p.Itens)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(Pedido pedido)
    {
        await _context.Pedido.AddAsync(pedido);
    }

    public Task UpdateAsync(Pedido pedido)
    {
        _context.Pedido.Update(pedido);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var pedido = await _context.Pedido.FindAsync(id);

        if (pedido is null)
            return;

        _context.Pedido.Remove(pedido);
    }
}
