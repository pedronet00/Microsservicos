using Microsoft.AspNetCore.Mvc;
using Pedidos.Application.DTOs;
using Pedidos.Application.Interfaces;

namespace Pedidos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service)
    {
        _service = service;
    }

    // GET api/pedidos
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pedidos = await _service.GetAllAsync();
        return Ok(pedidos);
    }

    // GET api/pedidos/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var pedido = await _service.GetByIdAsync(id);

        if (pedido is null)
            return NotFound();

        return Ok(pedido);
    }

    // POST api/pedidos
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PedidoDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var pedido = await _service.AddAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = pedido.Id },
            pedido
        );
    }

    // PUT api/pedidos/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PedidoDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var pedido = await _service.UpdateAsync(id, dto);

        if (pedido is null)
            return NotFound();

        return Ok(pedido);
    }

    // DELETE api/pedidos/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}
