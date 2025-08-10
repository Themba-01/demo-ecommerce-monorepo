using eCommerce.SharedLibrary.DTOs;
using eCommerce.SharedLibrary.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.DTOs.Conversions;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;

namespace ProductApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]

    public class ProductsController(IProduct productInterface): ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProducts(
        [FromQuery] bool? featured = null,
        [FromQuery] int limit = 20)
        {
            if (limit < 1 || limit > 100)
                return BadRequest("Limit must be between 1 and 100.");

            IEnumerable<Product> products;
            if (featured == true)
            {
                products = await productInterface.GetFeaturedAsync(limit);
            }
            else
            {
                products = await productInterface.GetAllAsync();
            }

            if (!products.Any())
                return NotFound("No products detected in the database");

            var (_, list) = ProductConversion.FromEntity(null!, products);
            return list!.Any() ? Ok(list) : NotFound("No products found");
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            var product = await productInterface.FindByIdAsync(id);
            if (product is null)
            return NotFound("Products requested not found");

            var (_product, _) = ProductConversion.FromEntity(product, null!);
            return _product is not null ? Ok(_product) : NotFound("Product not found");
        }
        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<Response>> CreateProduct(ProductDTO product)
        {
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var getEntity = ProductConversion.ToEntity(product);
            var response = await productInterface.CreateAsync(getEntity);
            return response.Flag is true? Ok(response) : BadRequest(response);
        }
        [HttpPut]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<Response>> UpdateProduct(ProductDTO product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var getEntity = ProductConversion.ToEntity(product);
            var response = await productInterface.UpdateAsync(getEntity);
            return response.Flag is true? Ok(response) : BadRequest(response);
        }
        [HttpDelete]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<Response>> DeleteProduct(ProductDTO product)
        {
            var getEntity = ProductConversion.ToEntity(product);
            var response = await productInterface.DeleteAsync(getEntity);
            return response.Flag is true? Ok(response) : BadRequest(response);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> SearchProducts(
            [FromQuery] string query,
            [FromQuery] int limit = 20,
            [FromQuery] int page = 1,
            [FromQuery] string sort = "name_asc")
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query cannot be empty.");
            if (limit < 1 || limit > 100)
                return BadRequest("Limit must be between 1 and 100.");
            if (page < 1)
                return BadRequest("Page must be greater than 0.");
            if (!new[] { "price_asc", "price_desc", "name_asc", "name_desc" }.Contains(sort))
                return BadRequest("Invalid sort option.");

            var products = await productInterface.SearchAsync(query, limit, page, sort);
            if (!products.Any())
                return NotFound("No products found for the search query.");

            var (_, list) = ProductConversion.FromEntity(null!, products);
            return list!.Any() ? Ok(list) : NotFound("No products found.");
        }

        [HttpGet("search/count")]
        public async Task<ActionResult<int>> SearchProductsCount([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query cannot be empty.");

            var count = await productInterface.SearchCountAsync(query);
            return Ok(new { count });
        }

        [HttpPut("{id:int}/stock")]
        [AllowAnonymous]
        public async Task<ActionResult<Response>> UpdateProductStock(int id, [FromBody] StockUpdateDTO stockUpdate)
        {
            if (!ModelState.IsValid || stockUpdate.Quantity < 0)
                return BadRequest(new Response(false, "Invalid stock quantity"));
            var response = await productInterface.UpdateStockAsync(id, stockUpdate.Quantity);
            return response.Flag ? Ok(response) : BadRequest(response);
        }

        [HttpPut("variants/{variantId:int}/stock")]
        [AllowAnonymous]
        public async Task<ActionResult<Response>> UpdateVariantStock(int variantId, [FromBody] StockUpdateDTO stockUpdate)
        {
            if (!ModelState.IsValid || stockUpdate.Quantity < 0)
                return BadRequest(new Response(false, "Invalid stock quantity"));
            var response = await productInterface.UpdateVariantStockAsync(variantId, stockUpdate.Quantity);
            return response.Flag ? Ok(response) : BadRequest(response);
        }      
    }
}