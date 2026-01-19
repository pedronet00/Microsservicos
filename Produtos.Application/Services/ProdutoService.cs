using AutoMapper;
using Produtos.Application.DTO;
using Produtos.Application.Interfaces;
using Produtos.Application.ViewModel;
using Produtos.Domain.Entities;
using Produtos.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Produtos.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repo;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public ProdutoService(IProdutoRepository repo, IMapper mapper, IUnitOfWork uow)
    {
        _repo = repo;
        _mapper = mapper;
        _uow = uow;
    }

    public async Task<ProdutoViewModel> AddAsync(ProdutoDTO produto)
    {
        var entity = _mapper.Map<Produto>(produto);

        await _repo.AddAsync(entity);
        await _uow.CommitAsync();

        var vm = _mapper.Map<ProdutoViewModel>(entity);

        return vm;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var produto = await _repo.GetByIdAsync(id);

        if (produto == null)
            return false;

        await _repo.DeleteAsync(id);

        await _uow.CommitAsync();

        return true;
    }

    public async Task<IEnumerable<ProdutoViewModel>> GetAllAsync()
    {
        var produtos = await _repo.GetAllAsync();

        var produtosVm = _mapper.Map<IEnumerable<ProdutoViewModel>>(produtos);

        return produtosVm;
    }

    public async Task<ProdutoViewModel> GetByIdAsync(int id)
    {
        var produto = await _repo.GetByIdAsync(id);

        var produtoVm = _mapper.Map<ProdutoViewModel>(produto);

        return produtoVm;
    }

    public async Task<ProdutoViewModel> UpdateAsync(ProdutoDTO dto)
    {
        var entity = await _repo.GetByIdAsync(dto.Id);

        if (entity == null)
            throw new Exception("Produto não encontrado");

        _mapper.Map(dto, entity);

        await _uow.CommitAsync();

        return _mapper.Map<ProdutoViewModel>(entity);
    }

    public async Task<ProdutoViewModel> DebitarEstoque(int produtoId, int quantidadeDebitada)
    {
        var produto = await _repo.GetByIdAsync(produtoId);

        produto.Estoque = produto.Estoque - quantidadeDebitada;

        //await _repo.UpdateAsync(produto);

        await _uow.CommitAsync();

        var vm = _mapper.Map<ProdutoViewModel>(produto);

        return vm;
    }

    public async Task<bool> ValidarEstoque(int produtoId, int quantidadeSolicitada)
    {
        var produto = await _repo.GetByIdAsync(produtoId);

        if (produto == null)
        {
            throw new Exception("Produto não existe.");
            return false;
        }

        if(produto.Estoque >= quantidadeSolicitada)
        {
            return true;
        }

        return false;
    }
}
