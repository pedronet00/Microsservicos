using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Produtos.Application.DTO;
using Produtos.Application.DTO.External;
using Produtos.Application.Interfaces;

namespace Produtos.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutoController(IProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProdutos()
    {
        var produtos = await _service.GetAllAsync();
        return Ok(produtos);
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<IActionResult> GetProdutoById(int id)
    {
        var produto = await _service.GetByIdAsync(id);
        if (produto == null)
            return NotFound();
        return Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduto([FromBody] ProdutoDTO produtoDto)
    {
        var createdProduto = await _service.AddAsync(produtoDto);
        return CreatedAtAction(nameof(GetProdutoById), new { id = createdProduto.Id }, createdProduto);
    }

    [HttpPut]
    [Route("{id:int}")]
    public async Task<IActionResult> UpdateProduto(int id, [FromBody] ProdutoDTO produtoDto)
    {
        var updatedProduto = await _service.UpdateAsync(produtoDto);
        if (updatedProduto == null)
            return NotFound();
        return Ok(updatedProduto);
    }

    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> DeleteProduto(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }

    [HttpGet]
    [Route("ValidarEstoquePedido")]
    
    public async Task<IActionResult> ValidarEstoque([FromQuery] int produtoId, int quantidadeSolicitada)
    {
        var result = await _service.ValidarEstoque(produtoId, quantidadeSolicitada);

        return new JsonResult(result);
    }

    [HttpPost("debitar-estoque")]
    public async Task<IActionResult> DebitarEstoque([FromBody] DebitarEstoqueRequest request)
    {
        var result = await _service.DebitarEstoque(
            request.ProdutoId,
            request.QuantidadeDebitada
        );

        return Ok(result);
    }

}
