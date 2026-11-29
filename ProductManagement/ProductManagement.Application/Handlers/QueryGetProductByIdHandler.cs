using AutoMapper;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Application.Handlers
{
    public class QueryGetProductByIdHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        public QueryGetProductByIdHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }
        public async Task<ProductResponse> Handle(Guid id)
        {
            var result = await _productRepository.GetProductById(id);
            return _mapper.Map<ProductResponse>(result);
        }
    }
}
