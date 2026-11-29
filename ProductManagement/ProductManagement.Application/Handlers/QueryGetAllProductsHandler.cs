using AutoMapper;
using MediatR;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Application.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagement.Application.Handlers
{
    public class QueryGetAllProductsHandler : IRequestHandler<QueryGetAllProducts, List<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public QueryGetAllProductsHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<List<ProductResponse>> Handle(QueryGetAllProducts command, CancellationToken cancellationToken)
        {
            var result = await _productRepository.GetAllProducts(cancellationToken);
            return _mapper.Map<List<ProductResponse>>(result);
        }
    }
}
