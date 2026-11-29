using AutoMapper;
using ProductManagement.Application.Commands;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Application.Handlers
{
    public class CommandCreateProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CommandCreateProductHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<ProductResponse> Handle(CommandCreateProduct command)
        {
            var product = _mapper.Map<ProductManagement.Domain.Entities.Product>(command);
            var result = await _productRepository.CreateProduct(product);
            return _mapper.Map<ProductResponse>(result);
        }
    }
}
