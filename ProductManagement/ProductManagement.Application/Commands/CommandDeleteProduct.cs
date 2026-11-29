using MediatR;

namespace ProductManagement.Application.Commands
{
    public record CommandDeleteProduct
    (
        Guid Id
    ):IRequest<bool>;
}
