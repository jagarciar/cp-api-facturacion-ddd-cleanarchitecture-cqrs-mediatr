using AutoMapper;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagement.Application.Handlers
{
    public class QueryGetAllProductsHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public QueryGetAllProductsHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<List<ProductResponse>> Handle()
        {
            var result = await _productRepository.GetAllProducts();
            return _mapper.Map<List<ProductResponse>>(result);
        }
    }
}
