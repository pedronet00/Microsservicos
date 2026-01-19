using Pedidos.Application.DTO.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Application.External;

public class ProdutosHttpClient : IProdutosHttpClient
{
    private readonly HttpClient _httpClient;

    public ProdutosHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProdutoResponse?> GetProdutoAsync(int produtoId)
    {
        var response = await _httpClient.GetAsync($"/api/produto/{produtoId}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<ProdutoResponse>();
    }

    public async Task<bool> ValidarEstoqueAsync(int produtoId, int quantidadeSolicitada)
    {
        var response = await _httpClient.GetAsync(
            $"/api/Produto/ValidarEstoquePedido?produtoId={produtoId}&quantidadeSolicitada={quantidadeSolicitada}"
        );

        return await response.Content.ReadFromJsonAsync<bool>();
    }

    public async Task<ProdutoResponse?> DebitarEstoqueAsync(int produtoId, int quantidadeDebitada)
    {
        var request = new DebitarEstoqueRequest
        {
            ProdutoId = produtoId,
            QuantidadeDebitada = quantidadeDebitada
        };

        var response = await _httpClient.PostAsJsonAsync(
            "/api/Produto/debitar-estoque",
            request
        );

        return await response.Content.ReadFromJsonAsync<ProdutoResponse>();
    }
}

