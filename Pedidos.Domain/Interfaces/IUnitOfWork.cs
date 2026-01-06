using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Domain.Interfaces;

public interface IUnitOfWork
{
    Task<bool> CommitAsync();

    Task<bool> RollbackAsync();
}
