using MediatR;
using ProductAgent.Application.Commands;
using ProductAgent.Application.Interfaces;
using ProductAgent.Application.Mappers;
using ProductAgent.Domain;
using ProductAgent.Domain.DTOs;

namespace ProductAgent.Application.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDTO>
    {
        private readonly IProductRepository _productRepository;

        public CreateProductCommandHandler(
            IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDTO> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string? imageName = null;
            string? imageURL = null;

            if (request.ImageFile != null && request.ImageFile.Length > 0)
            {
                var extension = Path.GetExtension(request.ImageFile.FileName);

                imageName = $"{Guid.NewGuid()}{extension}";

                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "products");

                Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, imageName);

                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.ImageFile.CopyToAsync(
                        stream,
                        cancellationToken);
                }

                imageURL = $"/uploads/products/{imageName}";
            }

            ProductModel product = new ProductModel
            {
                Id = Guid.NewGuid(),
                ProductName = request.ProductName,
                ProductDescription = request.ProductDescription,
                BrandName = request.BrandName,
                Category = request.Category,
                ImageName = imageName,
                ImageURL = imageURL,
                Price = request.Price,
                Quantity = request.Quantity
            };

            ProductModel createdProduct =
                await _productRepository.CreateProductAsync(
                    product,
                    cancellationToken);

            return createdProduct.ToMapProduct();
        }
    }
}