using Pedidos.Application.DTO.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Application.External;

public interface IProdutosHttpClient
{
    Task<ProdutoResponse?> GetProdutoAsync(int produtoId);
}
