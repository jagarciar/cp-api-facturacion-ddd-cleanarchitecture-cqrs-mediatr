using MediatR;
using ProductManagement.Application.Commands;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Application.Handlers
{
    public class CommandDeleteProductHandler : IRequestHandler<CommandDeleteProduct, bool>
    {
        private readonly IProductRepository _productRepository;

        public CommandDeleteProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(CommandDeleteProduct command, CancellationToken cancellationToken)
        {
            return await _productRepository.DeleteProduct(command.Id, cancellationToken);
        }

    }
}
