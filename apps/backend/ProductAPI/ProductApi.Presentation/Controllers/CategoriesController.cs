using eCommerce.SharedLibrary.DTOs;
using eCommerce.SharedLibrary.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.DTOs.Conversions;
using ProductApi.Application.Interfaces;

namespace ProductApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class CategoriesController(IProduct productInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategories()
        {
            var categories = await productInterface.GetCategoriesAsync();
            if (!categories.Any())
                return NotFound("No categories detected in the database");

            var (_, list) = CategoryConversion.FromEntity(null!, categories);
            return list!.Any() ? Ok(list) : NotFound("No categories found");
        }

        [HttpGet("{categoryId:int}/products")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProductsByCategory(int categoryId, [FromQuery] int limit = 20, [FromQuery] int page = 1)
        {
            if (limit < 1 || limit > 100)
                return BadRequest("Limit must be between 1 and 100.");
            if (page < 1)
                return BadRequest("Page must be greater than 0.");

            var products = await productInterface.GetProductsByCategoryAsync(categoryId, limit, page);
            if (!products.Any())
                return NotFound("No products found for the specified category");

            var (_, list) = ProductConversion.FromEntity(null!, products);
            return list!.Any() ? Ok(list) : NotFound("No products found");
        }

        [HttpGet("{categoryId:int}/product-count")]
        public async Task<ActionResult<int>> GetProductCountByCategory(int categoryId)
        {
            var count = await productInterface.GetProductsByCategoryCountAsync(categoryId);
            return Ok(count);
        }
    }
}