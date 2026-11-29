using MediatR;
using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Queries
{
    public record QueryGetAllProducts():IRequest<List<ProductResponse>>;
}
