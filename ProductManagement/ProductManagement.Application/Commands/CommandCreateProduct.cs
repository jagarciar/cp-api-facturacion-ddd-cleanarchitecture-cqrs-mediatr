using MediatR;
using ProductManagement.Application.DTOs;
using ProductManagement.Domain.ValueObjects;

namespace ProductManagement.Application.Commands
{
    public record CommandCreateProduct
    (
        string Name,
        DateOnly ProductionDate,
        DateOnly ExpirationDate,
        ProductType Type,
        decimal Value
    ) : IRequest<ProductResponse>;
}
