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
        var response = await _httpClient.GetAsync($"/api/Produto/{produtoId}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<ProdutoResponse>();
    }
}
