using AutoMapper;
using Pedidos.Application.DTOs;
using Pedidos.Application.External;
using Pedidos.Application.Interfaces;
using Pedidos.Application.ViewModels;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Interfaces;

namespace Pedidos.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _repository;
    private readonly IProdutosHttpClient _produtosHttpClient;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PedidoService(
        IPedidoRepository repository,
        IUnitOfWork uow,
        IMapper mapper,
        IProdutosHttpClient produtosHttpClient)
    {
        _repository = repository;
        _uow = uow;
        _mapper = mapper;
        _produtosHttpClient = produtosHttpClient;
    }

    public async Task<PedidoViewModel?> GetByIdAsync(Guid id)
    {
        var pedido = await _repository.GetByIdAsync(id);

        if (pedido is null)
            return null;

        return _mapper.Map<PedidoViewModel>(pedido);
    }

    public async Task<IReadOnlyList<PedidoViewModel>> GetAllAsync()
    {
        var pedidos = await _repository.GetAllAsync();
        return _mapper.Map<IReadOnlyList<PedidoViewModel>>(pedidos);
    }

    public async Task<PedidoViewModel> AddAsync(PedidoDTO dto)
    {
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            DataCriacao = DateTime.UtcNow
        };

        foreach (var item in dto.Itens)
        {
            var produto = await _produtosHttpClient.GetProdutoAsync(item.ProdutoId);

            if (produto == null)
                throw new Exception($"Produto {item.ProdutoId} não encontrado");

            var temEstoque = await _produtosHttpClient
                .ValidarEstoqueAsync(item.ProdutoId, item.Quantidade);

            if (!temEstoque)
                throw new Exception($"Estoque insuficiente para o produto {produto.Nome}");

            pedido.Itens.Add(new PedidoItem
            {
                Id = Guid.NewGuid(),
                ProdutoId = produto.Id,
                NomeProduto = produto.Nome,      // snapshot
                PrecoUnitario = produto.Preco,   // snapshot
                Quantidade = item.Quantidade
            });
        }

        pedido.ValorTotal = pedido.Itens.Sum(i => i.Subtotal);

        await _repository.AddAsync(pedido);

        foreach (var item in pedido.Itens)
        {
            await _produtosHttpClient
                .DebitarEstoqueAsync(item.ProdutoId, item.Quantidade);
        }

        await _uow.CommitAsync();

        return _mapper.Map<PedidoViewModel>(pedido);
    }


    public async Task<PedidoViewModel?> UpdateAsync(Guid id, PedidoDTO dto)
    {
        var pedido = await _repository.GetByIdAsync(id);

        if (pedido is null)
            return null;

        pedido.Itens.Clear();

        foreach (var item in dto.Itens)
        {
            pedido.Itens.Add(new PedidoItem
            {
                Id = Guid.NewGuid(),
                ProdutoId = item.ProdutoId,
                Quantidade = item.Quantidade
            });
        }

        await _repository.UpdateAsync(pedido);
        await _uow.CommitAsync();

        return _mapper.Map<PedidoViewModel>(pedido);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
        await _uow.CommitAsync();
        return true;
    }
}
