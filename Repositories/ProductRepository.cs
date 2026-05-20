using CrudDemo.Data;
using CrudDemo.Models;
using Microsoft.EntityFrameworkCore;


public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> UpdateAsync(int id, Product product)
    {
        var existingProduct = await _context.Products.FindAsync(id);

        if(existingProduct == null)
        {
            return null;
        }

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;

        await _context.SaveChangesAsync();

        return existingProduct;
    }

    public async Task<Product?> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if(product == null)
        {
            return null;
        }

        _context.Products.Remove(product);

        await _context.SaveChangesAsync();

        return product;
    }
}