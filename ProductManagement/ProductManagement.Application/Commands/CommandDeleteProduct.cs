using MediatR;

namespace ProductManagement.Application.Commands
{
    public record CommandDeleteProduct
    (
        Guid id
    ):IRequest<bool>;
}
