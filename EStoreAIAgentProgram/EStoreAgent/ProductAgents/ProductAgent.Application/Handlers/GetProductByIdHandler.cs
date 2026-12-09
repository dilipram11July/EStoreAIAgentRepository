using MediatR;
using MediatR.Pipeline;
using ProductAgent.Application.Interfaces;
using ProductAgent.Application.Mappers;
using ProductAgent.Application.Queries;
using ProductAgent.Domain;
using ProductAgent.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAgent.Application.Handlers
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDTO>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdHandler(IProductRepository productRepository)
        {
             _productRepository = productRepository;
        }

        public async Task<ProductDTO> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            ProductModel productModel = await _productRepository.GetProductByIdAsync(request.Id, cancellationToken);
            return productModel.ToMapProduct();
        }
    }
}
