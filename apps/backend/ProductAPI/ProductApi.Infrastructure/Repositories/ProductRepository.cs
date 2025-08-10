using System.Linq.Expressions;
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;
using ProductApi.Infrastructure.Data;
namespace ProductApi.Infrastructure.Repositories
{
    public class ProductRepository(ProductDbContext context) : IProduct
    {
        public async Task<Response> CreateAsync(Product entity)
        {
            try
            {
                var getProduct = await GetByAsync(u => u.Name! == entity.Name);
                if (getProduct != null && !string.IsNullOrEmpty(getProduct.Name))
                    return new Response(false, $"{entity.Name} already added!");

                var currentEntity = context.Products.Add(entity).Entity;
                await context.SaveChangesAsync();
                if (currentEntity is not null && currentEntity.Id > 0)
                    return new Response(true, $"{entity.Name} added to the database successfully");
                else
                    return new Response(false, "Error whilest adding product");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error occurred adding new product");
            }
        }

        public async Task<Response> DeleteAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                    return new Response(false, $"{entity.Name} not found");

                context.Products.Remove(product);
                await context.SaveChangesAsync();
                return new Response(true, $"{entity.Name} is deleted successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(true, "Error occurred deleting the product");
            }
        }

        public async Task<Product> FindByIdAsync(int id)
        {
            try
            {
                var product = await context.Products
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.Attributes)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id);
                return product is not null ? product : null;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred retrieving product");
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                var products = await context.Products
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.Attributes)
                    .AsNoTracking()
                    .ToListAsync();
                return products is not null ? products : null;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred retrieving products");
            }
        }

        public async Task<Product> GetByAsync(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var product = await context.Products
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.Attributes)
                    .AsNoTracking()
                    .Where(predicate)
                    .FirstOrDefaultAsync();
                return product is not null ? product : null;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new InvalidOperationException("Error occurred retrieving the product");
            }
        }

        public async Task<IEnumerable<Product>> GetFeaturedAsync(int limit)
        {
            try
            {
                return await context.Products
                    .AsNoTracking()
                    .Where(p => p.IsFeatured)
                    .Take(limit)
                    .ToListAsync() ?? new List<Product>();
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred retrieving featured products");
            }
        }

        public async Task<Response> UpdateAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                    return new Response(false, $"{entity.Name} not found");

                context.Entry(product).State = EntityState.Detached;
                context.Products.Update(entity);
                await context.SaveChangesAsync();
                return new Response(true, $"{entity.Name} is updated successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error occurred while updating the product");
            }
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            try
            {
                return await context.Categories.AsNoTracking().ToListAsync() ?? new List<Category>();
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred retrieving categories");
            }
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId, int limit, int page)
        {
            try
            {
                return await context.Products
                    .AsNoTracking()
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.Attributes)
                    .Where(p => p.CategoryId == categoryId)
                    .Skip((page - 1) * limit)
                    .Take(limit)
                    .ToListAsync() ?? new List<Product>();
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred retrieving products by category");
            }
        }

        public async Task<int> GetProductsByCategoryCountAsync(int categoryId)
        {
            try
            {
                return await context.Products
                    .AsNoTracking()
                    .CountAsync(p => p.CategoryId == categoryId);
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred counting products by category");
            }
        }
        
        public async Task<IEnumerable<Product>> SearchAsync(string query, int limit, int page, string sort)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return new List<Product>();

                var queryable = context.Products
                    .AsNoTracking()
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.Attributes)
                    .Include(p => p.Category)
                    .Where(p => EF.Functions.Contains(p.Name, $"\"{query}*\"") ||
                                context.ProductAttributes.Any(pa => pa.ProductId == p.Id &&
                                    (EF.Functions.Contains(pa.Key, $"\"{query}*\"") ||
                                    EF.Functions.Contains(pa.Value, $"\"{query}*\""))) ||
                                EF.Functions.Contains(p.Category.Description, $"\"{query}*\""));

                queryable = sort switch
                {
                    "price_asc" => queryable.OrderBy(p => p.Price),
                    "price_desc" => queryable.OrderByDescending(p => p.Price),
                    "name_asc" => queryable.OrderBy(p => p.Name),
                    "name_desc" => queryable.OrderByDescending(p => p.Name),
                    _ => queryable.OrderBy(p => p.Name) // Default to name_asc
                };

                return await queryable
                    .Skip((page - 1) * limit)
                    .Take(limit)
                    .ToListAsync() ?? new List<Product>();
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred searching products");
            }
        }

        public async Task<int> SearchCountAsync(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return 0;

                return await context.Products
                    .AsNoTracking()
                    .Include(p => p.Category)
                    .Where(p => EF.Functions.Contains(p.Name, $"\"{query}*\"") ||
                                context.ProductAttributes.Any(pa => pa.ProductId == p.Id &&
                                    (EF.Functions.Contains(pa.Key, $"\"{query}*\"") ||
                                    EF.Functions.Contains(pa.Value, $"\"{query}*\""))) ||
                                EF.Functions.Contains(p.Category.Description, $"\"{query}*\""))
                    .CountAsync();
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred counting search results");
            }
        }

        public async Task<Response> UpdateStockAsync(int productId, int quantity)
        {
            try
            {
                var product = await context.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == productId);
                if (product == null)
                    return new Response(false, "Product not found");

                if (product.Quantity < quantity)
                    return new Response(false, "Insufficient stock");

                product.Quantity -= quantity;
                if (product.Quantity < 0)
                    return new Response(false, "Stock cannot be negative");

                product.Version++;
                context.Products.Update(product);
                await context.SaveChangesAsync();
                return new Response(true, "Stock updated successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error updating stock");
            }
        }

        public async Task<Response> UpdateVariantStockAsync(int variantId, int quantity)
        {
            try
            {
                var product = await context.Products
                    .Include(p => p.Variants)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Variants.Any(v => v.Id == variantId));
                if (product == null)
                    return new Response(false, "Product variant not found");

                var variant = product.Variants.FirstOrDefault(v => v.Id == variantId);
                if (variant == null)
                    return new Response(false, "Variant not found");

                if (variant.StockQuantity < quantity)
                    return new Response(false, "Insufficient stock");

                variant.StockQuantity -= quantity;
                if (variant.StockQuantity < 0)
                    return new Response(false, "Stock cannot be negative");

                product.Version++;
                context.Products.Update(product);
                await context.SaveChangesAsync();
                return new Response(true, "Stock updated successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error updating variant stock");
            }
        }       
    }
}