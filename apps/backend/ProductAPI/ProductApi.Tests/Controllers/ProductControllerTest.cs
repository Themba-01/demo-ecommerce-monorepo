using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;
using ProductApi.Presentation.Controllers;
using eCommerce.SharedLibrary.Responses;

namespace ProductApi.Tests.Controllers
{
    public class ProductControllerTest
    {
        private readonly IProduct productInterface;
        private readonly ProductsController productsController;

        public ProductControllerTest()
        {
            productInterface = A.Fake<IProduct>();
            productsController = new ProductsController(productInterface);
        }

        [Fact]
        public async Task GetProduct_WhenProductExists_ReturnOkResponseWithProducts()
        {
            //Arrange
            var products = new List<Product>()
            {
                new(){Id =1, Name = "Product 1", Quantity = 10, Price = 100.70m},
                new(){Id =2, Name = "Product 2", Quantity = 110, Price = 100.70m}   
            };
            A.CallTo(() => productInterface.GetAllAsync()).Returns(products);

            //Act
            var result = await productsController.GetProducts();

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var returnedProducts = okResult.Value as IEnumerable<ProductDTO>;
            returnedProducts.Should().NotBeNull();
            returnedProducts!.First().Id.Should().Be(1);
            returnedProducts!.Last().Id.Should().Be(2);
        }

        [Fact]
        public async Task GetProducts_WhenNoProductsExist_ReturnsNotFound()
        {
            //Arrange
            var products = new List<Product>();
            A.CallTo(() => productInterface.GetAllAsync()).Returns(products);

            //Act
            var result = await productsController.GetProducts();

            //Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            notFoundResult.Value.Should().Be("No products detected in the database");
        }

        [Fact]
        public async Task GetProduct_WhenProductExists_ReturnsOkWithProduct()
        {
            //Arrange
            var product = new Product { Id = 1, Name = "Product 1", Quantity = 10, Price = 100.70m };
            A.CallTo(() => productInterface.FindByIdAsync(1)).Returns(product);

            //Act
            var result = await productsController.GetProduct(1);

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
            var returnedProduct = okResult.Value as ProductDTO;
            returnedProduct.Should().NotBeNull();
            returnedProduct!.Id.Should().Be(1);
        }

        [Fact]
        public async Task GetProduct_WhenProductDoesNotExist_ReturnsNotFound()
        {
            //Arrange
            A.CallTo(() => productInterface.FindByIdAsync(999)).Returns(Task.FromResult<Product>(null!));

            //Act
            var result = await productsController.GetProduct(999);

            //Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            notFoundResult.Value.Should().Be("Products requested not found");
        }

        [Fact]
        public async Task CreateProduct_WhenValidInput_ReturnsOkWithResponse()
        {
            //Arrange
            var productDto = new ProductDTO(1, "New Product", 5, 50.00m);
            var response = new Response { Flag = true, Message = "Product created" };
            A.CallTo(() => productInterface.CreateAsync(A<Product>.That.Matches(p => 
                p.Id == productDto.Id && 
                p.Name == productDto.Name && 
                p.Quantity == productDto.Quantity && 
                p.Price == productDto.Price))).Returns(Task.FromResult(response));
            productsController.ModelState.Clear();

            //Act
            var result = await productsController.CreateProduct(productDto);

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull("because a valid product should return OK");
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
            var returnedResponse = okResult.Value as Response;
            returnedResponse.Should().NotBeNull();
            returnedResponse!.Flag.Should().BeTrue();
        }

        [Fact]
        public async Task CreateProduct_WhenInvalidModelState_ReturnsBadRequest()
        {
            //Arrange
            var productDto = new ProductDTO(0, "", 0, 0m);
            productsController.ModelState.AddModelError("Name", "Name is required");

            //Act
            var result = await productsController.CreateProduct(productDto);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            badRequestResult.Value.Should().BeOfType<SerializableError>();
        }

        [Fact]
        public async Task CreateProduct_WhenCreationFails_ReturnsBadRequest()
        {
            //Arrange
            var productDto = new ProductDTO(1, "New Product", 5, 50.00m);
            var response = new Response { Flag = false, Message = "Creation failed" };
            A.CallTo(() => productInterface.CreateAsync(A<Product>.That.Matches(p => 
                p.Id == productDto.Id && 
                p.Name == productDto.Name && 
                p.Quantity == productDto.Quantity && 
                p.Price == productDto.Price))).Returns(Task.FromResult(response));
            productsController.ModelState.Clear();

            //Act
            var result = await productsController.CreateProduct(productDto);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            var returnedResponse = badRequestResult.Value as Response;
            returnedResponse!.Flag.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateProduct_WhenValidInput_ReturnsOkWithResponse()
        {
            //Arrange
            var productDto = new ProductDTO(1, "Updated Product", 15, 75.00m);
            var response = new Response { Flag = true, Message = "Product updated" };
            A.CallTo(() => productInterface.UpdateAsync(A<Product>.That.Matches(p => 
                p.Id == productDto.Id && 
                p.Name == productDto.Name && 
                p.Quantity == productDto.Quantity && 
                p.Price == productDto.Price))).Returns(Task.FromResult(response));
            productsController.ModelState.Clear();

            //Act
            var result = await productsController.UpdateProduct(productDto);

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull("because a valid update should return OK");
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
            var returnedResponse = okResult.Value as Response;
            returnedResponse.Should().NotBeNull();
            returnedResponse!.Flag.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateProduct_WhenInvalidModelState_ReturnsBadRequest()
        {
            //Arrange
            var productDto = new ProductDTO(0, "", 0, 0m);
            productsController.ModelState.AddModelError("Price", "Price is required");

            //Act
            var result = await productsController.UpdateProduct(productDto);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task DeleteProduct_WhenDeletionSucceeds_ReturnsOkWithResponse()
        {
            //Arrange
            var productDto = new ProductDTO(1, "Product 1", 10, 100.70m);
            var response = new Response { Flag = true, Message = "Product deleted" };
            A.CallTo(() => productInterface.DeleteAsync(A<Product>.That.Matches(p => 
                p.Id == productDto.Id && 
                p.Name == productDto.Name && 
                p.Quantity == productDto.Quantity && 
                p.Price == productDto.Price))).Returns(Task.FromResult(response));
            productsController.ModelState.Clear();

            //Act
            var result = await productsController.DeleteProduct(productDto);

            //Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull("because a successful deletion should return OK");
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
            var returnedResponse = okResult.Value as Response;
            returnedResponse.Should().NotBeNull();
            returnedResponse!.Flag.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteProduct_WhenDeletionFails_ReturnsBadRequest()
        {
            //Arrange
            var productDto = new ProductDTO(1, "Product 1", 10, 100.70m);
            var response = new Response { Flag = false, Message = "Deletion failed" };
            A.CallTo(() => productInterface.DeleteAsync(A<Product>.That.Matches(p => 
                p.Id == productDto.Id && 
                p.Name == productDto.Name && 
                p.Quantity == productDto.Quantity && 
                p.Price == productDto.Price))).Returns(Task.FromResult(response));
            productsController.ModelState.Clear();

            //Act
            var result = await productsController.DeleteProduct(productDto);

            //Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            var returnedResponse = badRequestResult.Value as Response;
            returnedResponse!.Flag.Should().BeFalse();
        }
    }
}