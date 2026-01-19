using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Produtos.Application.DTO.External;

public class DebitarEstoqueRequest
{
    public int ProdutoId { get; set; }
    public int QuantidadeDebitada { get; set; }
}
