using AutoMapper;
using MediatR;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Exceptions;
using ProductManagement.Application.Interfaces;
using ProductManagement.Application.Queries;

namespace ProductManagement.Application.Handlers
{
    public class QueryGetProductByIdHandler : IRequestHandler<QueryGetProductById, ProductResponse>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        public QueryGetProductByIdHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }
        public async Task<ProductResponse> Handle(QueryGetProductById command, CancellationToken cancellationToken)
        {
            var result = await _productRepository.GetProductById(command.Id, cancellationToken);
            if (result == null)
            {
                throw new ExceptionApplication("Product not found.");
            }
            return _mapper.Map<ProductResponse>(result);
        }
    }
}
