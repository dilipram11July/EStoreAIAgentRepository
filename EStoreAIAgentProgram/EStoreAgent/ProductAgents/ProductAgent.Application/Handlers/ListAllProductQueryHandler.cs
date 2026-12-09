using MediatR;
using ProductAgent.Application.Interfaces;
using ProductAgent.Application.Mappers;
using ProductAgent.Application.Queries;
using ProductAgent.Domain;
using ProductAgent.Domain.DTOs;

namespace ProductAgent.Application.Handlers
{
    public class ListAllProductQueryHandler : IRequestHandler<ListAllProductQuery, List<ProductDTO> >
    {
        private readonly IProductRepository _productRepository;

        public ListAllProductQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<List<ProductDTO>> Handle(ListAllProductQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);

            return products.ToMapProducts();
        }
    }
}
