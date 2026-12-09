using Microsoft.EntityFrameworkCore;
using ProductAgent.Application.Interfaces;
using ProductAgent.Domain;
using ProductAgent.Infrastructure.Data;
using System.Transactions;

namespace ProductAgent.Infrastructure
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all products
        public async Task<List<ProductModel>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ProductModel> GetProductByIdAsync(Guid id, CancellationToken cancellationToken)
        {
             var productModel = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if(productModel == null)
            {
                throw new KeyNotFoundException($"Product with ID {productModel.Id} not found.");
            }
            return productModel;
        }


        public async Task<bool> DeleteProductByIdAsync(Guid id,CancellationToken cancellationToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var productModel = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

                if (productModel == null)
                {
                    throw new KeyNotFoundException($"Product with ID {id} not found.");
                }
                _context.Products.Remove(productModel);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }


        public async Task<ProductModel> UpdateProductByIdAsync(ProductModel product, CancellationToken cancellationToken)
        {
            ProductModel? existingProduct = await _context.Products
                .FirstOrDefaultAsync(
                    p => p.Id == product.Id,
                    cancellationToken);

            if (existingProduct == null)
            {
                throw new KeyNotFoundException(
                    $"Product with ID {product.Id} not found.");
            }

            existingProduct.ProductName = product.ProductName;
            existingProduct.ProductDescription = product.ProductDescription;
            existingProduct.BrandName = product.BrandName;
            existingProduct.Category = product.Category;
            existingProduct.ImageName = product.ImageName;
            existingProduct.ImageURL = product.ImageURL;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;

            await _context.SaveChangesAsync(cancellationToken);

            return existingProduct;
        }

        public async Task<ProductModel> CreateProductAsync(ProductModel product, CancellationToken cancellationToken)
        {
            await _context.Products.AddAsync(product, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return product;
        }

    }
}
