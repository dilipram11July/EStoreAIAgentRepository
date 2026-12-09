using MediatR;
using Microsoft.AspNetCore.Http;
using ProductAgent.Domain.DTOs;

namespace ProductAgent.Application.Commands
{
    public record CreateProductCommand : IRequest<ProductDTO>
    {
        public string ProductName { get; init; } = string.Empty;
        public string ProductDescription { get; init; } = string.Empty;
        public string BrandName { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
        public IFormFile? ImageFile { get; init; }
        public decimal Price { get; init; }
        public int Quantity { get; init; }
    }
}