using Microsoft.EntityFrameworkCore;
using Produtos.Domain.Entities;
using Produtos.Domain.Interfaces;
using Produtos.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Produtos.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Produto produto)
    {
        await _context.Produto.AddAsync(produto);
    }

    public async Task DeleteAsync(int id)
    {
        var produto = await _context.Produto.Where(x => x.Id == id).SingleAsync();

        _context.Produto.Remove(produto);
    }

    public async Task<IEnumerable<Produto>> GetAllAsync()
    {
        return await _context.Produto.ToListAsync();
    }

    public async Task<Produto> GetByIdAsync(int id)
    {
        return await _context.Produto.Where(x => x.Id == id).SingleAsync();
    }

    public async Task UpdateAsync(Produto produto)
    {
        _context.Produto.Update(produto);
    }
}
