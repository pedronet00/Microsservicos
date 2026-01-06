using AutoMapper;
using Produtos.Application.DTO;
using Produtos.Application.ViewModel;
using Produtos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Produtos.Application.Mappings;

public class DomainToDTOMappingProfile : Profile
{
    public DomainToDTOMappingProfile()
    {
        // CreateMap<Source, Destination>();
        CreateMap<Produto, ProdutoDTO>().ReverseMap();
        CreateMap<Produto, ProdutoViewModel>().ReverseMap();
    }
}
