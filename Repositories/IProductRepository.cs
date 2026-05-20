using CrudDemo.Models;


public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<Product> CreateAsync(Product product);

    Task<Product?> UpdateAsync(int id, Product product);

    Task<Product?> DeleteAsync(int id);
}