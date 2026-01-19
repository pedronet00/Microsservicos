using Produtos.Application.DTO;
using Produtos.Application.ViewModel;
using Produtos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Produtos.Application.Interfaces;

public interface IProdutoService
{
    Task<IEnumerable<ProdutoViewModel>> GetAllAsync();

    Task<ProdutoViewModel> GetByIdAsync(int id);

    Task<ProdutoViewModel> AddAsync(ProdutoDTO produto);

    Task<ProdutoViewModel> UpdateAsync (ProdutoDTO produto);

    Task<bool> DeleteAsync(int id);

    Task<bool> ValidarEstoque(int produtoId, int quantidadeSolicitada);

    Task<ProdutoViewModel> DebitarEstoque(int produtoId, int quantidadeDebitada);
}
