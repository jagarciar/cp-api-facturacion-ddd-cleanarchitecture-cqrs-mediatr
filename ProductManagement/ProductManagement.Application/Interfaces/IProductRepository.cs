using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetProductById(Guid id, CancellationToken cancellationToken);
        Task<List<Product>> GetAllProducts(CancellationToken cancellationToken);
        Task<Product> CreateProduct(Product product, CancellationToken cancellationToken);
        Task<Product> UpdateProduct(Product product, CancellationToken cancellationToken);
        Task<bool> DeleteProduct(Guid id, CancellationToken cancellationToken);
    }
}
