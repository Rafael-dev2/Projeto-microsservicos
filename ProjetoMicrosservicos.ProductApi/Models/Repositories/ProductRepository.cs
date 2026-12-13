using Microsoft.EntityFrameworkCore;
using ProjetoMicrosservicos.ProductApi.Context;

namespace ProjetoMicrosservicos.ProductApi.Models.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _applicationDbContext;

    public ProductRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<IEnumerable<Product>> GetAll()
    {
        return await _applicationDbContext.Products
            .Include(c => c.Category)
            .ToListAsync();
    }

    public async Task<Product> GetById(int id)
    {
        return await _applicationDbContext.Products
            .Include(c => c.Category)
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<Product> Create(Product product)
    {
        _applicationDbContext.Products.Add(product);
        await _applicationDbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product> Update(Product product)
    {
        _applicationDbContext.Entry(product).State = EntityState.Modified;
        await _applicationDbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product> Delete(int id)
    {
        Product product = await GetById(id);
        _applicationDbContext.Remove(product);
        await _applicationDbContext.SaveChangesAsync();
        return product;
    }

}
