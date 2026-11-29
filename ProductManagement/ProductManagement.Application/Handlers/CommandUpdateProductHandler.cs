using AutoMapper;
using MediatR;
using ProductManagement.Application.Commands;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Exceptions;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Application.Handlers
{
    public class CommandUpdateProductHandler : IRequestHandler<CommandUpdateProduct, ProductResponse>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CommandUpdateProductHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<ProductResponse> Handle(CommandUpdateProduct command, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProductById(command.Id, cancellationToken);
            if (product == null)
            {
                throw new ExceptionApplication("Product not found.");
            }
            product.Update(command.ProductionDate, command.ExpirationDate, new Domain.ValueObjects.ProductName(command.Name), new Domain.ValueObjects.ProductValue(command.Value), command.Type);
            var result = await _productRepository.UpdateProduct(product, cancellationToken);
            return _mapper.Map<ProductResponse>(result);
        }

    }
}
