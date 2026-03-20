using OnlineStoreAPI.Models.Entities;

namespace OnlineStoreAPI.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProducts();

        Task<Product> GetProductById(int id);

        Task<Product> CreateProduct(Product product);

        Task<Product> UpdateProduct(int id, Product product);

        Task<bool> DeleteProduct(int id);
    }
}