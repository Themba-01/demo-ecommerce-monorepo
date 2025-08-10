using eCommerce.SharedLibrary.Interface;
using eCommerce.SharedLibrary.Responses;
using ProductApi.Domain.Entities;

namespace ProductApi.Application.Interfaces
{
    public interface IProduct : IGenericInterface<Product> 
    {
        Task<IEnumerable<Product>> GetFeaturedAsync(int limit);
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId, int limit, int page);
        Task<int> GetProductsByCategoryCountAsync(int categoryId);
        Task<IEnumerable<Product>> SearchAsync(string query, int limit, int page, string sort);
        Task<int> SearchCountAsync(string query);
        Task<Response> UpdateStockAsync(int productId, int quantity); 
        Task<Response> UpdateVariantStockAsync(int variantId, int quantity); 
    }
}