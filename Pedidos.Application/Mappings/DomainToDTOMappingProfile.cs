using AutoMapper;
using Pedidos.Application.ViewModels;
using Pedidos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Application.Mappings;

public class DomainToDTOMappingProfile : Profile
{
    public DomainToDTOMappingProfile()
    {
        CreateMap<Pedido, PedidoViewModel>().ReverseMap();
        CreateMap<PedidoItem, PedidoItemViewModel>().ReverseMap();
    }

}
