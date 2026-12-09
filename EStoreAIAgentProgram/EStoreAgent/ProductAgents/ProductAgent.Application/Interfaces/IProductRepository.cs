using ProductAgent.Domain;

namespace ProductAgent.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductModel>> GetAllAsync(CancellationToken cancellationToken);
        Task<ProductModel> GetProductByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<bool>DeleteProductByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<ProductModel>UpdateProductByIdAsync(ProductModel productModel, CancellationToken cancellationToken);
        Task<ProductModel> CreateProductAsync(ProductModel productModel, CancellationToken cancellationToken);
    }
}
