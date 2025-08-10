using Moq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductApi.Infrastructure.Data;
using ProductApi.Infrastructure.Repositories;
using ProductApi.Domain.Entities;
using eCommerce.SharedLibrary.Responses;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ProductApi.Tests.Infrastructure
{
    public class ProductRepositoryTest
    {
        private readonly Mock<ProductDbContext> _contextMock;
        private readonly Mock<DbSet<Product>> _productsMock;
        private readonly ProductRepository _repository;

        public ProductRepositoryTest()
        {
            _productsMock = new Mock<DbSet<Product>>();
            var data = new List<Product>().AsQueryable();
            _productsMock.As<IQueryable<Product>>().Setup(m => m.Provider).Returns(data.Provider);
            _productsMock.As<IQueryable<Product>>().Setup(m => m.Expression).Returns(data.Expression);
            _productsMock.As<IQueryable<Product>>().Setup(m => m.ElementType).Returns(data.ElementType);
            _productsMock.As<IQueryable<Product>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            _contextMock = new Mock<ProductDbContext>();
            _contextMock.Setup(c => c.Products).Returns(_productsMock.Object);

            _repository = new ProductRepository(_contextMock.Object);
        }

        [Fact]
        public async Task CreateAsync_NewProduct_ReturnsSuccessResponse()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            _productsMock.Setup(m => m.Where(It.Is<Expression<Func<Product, bool>>>(expr => expr.Compile()(new Product { Name = "Test" })))).Returns(new List<Product>().AsQueryable());
            _productsMock.Setup(m => m.Add(product));
            _contextMock.Setup(m => m.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var response = await _repository.CreateAsync(product);

            // Assert
            _productsMock.Verify(m => m.Add(product), Times.Once());
            _contextMock.Verify(m => m.SaveChangesAsync(default), Times.Once());
            response.Flag.Should().BeTrue();
            response.Message.Should().Be("Test added to the database successfully");
        }

        [Fact]
        public async Task CreateAsync_DuplicateName_ReturnsFailureResponse()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            var existing = new Product { Id = 2, Name = "Test", Quantity = 5, Price = 50m };
            _productsMock.Setup(m => m.Where(It.Is<Expression<Func<Product, bool>>>(expr => expr.Compile()(existing)))).Returns(new List<Product> { existing }.AsQueryable());
            _productsMock.Setup(m => m.FirstOrDefaultAsync(It.IsAny<Expression<Func<Product, bool>>>(), default)).ReturnsAsync(existing);

            // Act
            var response = await _repository.CreateAsync(product);

            // Assert
            _productsMock.Verify(m => m.Add(It.IsAny<Product>()), Times.Never());
            _contextMock.Verify(m => m.SaveChangesAsync(default), Times.Never());
            response.Flag.Should().BeFalse();
            response.Message.Should().Be("Test already added!");
        }

        [Fact]
        public async Task UpdateAsync_ExistingProduct_ReturnsSuccessResponse()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Updated", Quantity = 15, Price = 150m };
            var existing = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            var entryMock = new Mock<EntityEntry<Product>>(existing);
            entryMock.SetupProperty(e => e.State, EntityState.Unchanged); // Initial state
            _productsMock.Setup(m => m.FindAsync(1)).ReturnsAsync(existing);
            _contextMock.Setup(m => m.Entry(existing)).Returns(entryMock.Object);
            _productsMock.Setup(m => m.Update(product));
            _contextMock.Setup(m => m.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var response = await _repository.UpdateAsync(product);

            // Assert
            _productsMock.Verify(m => m.Update(product), Times.Once());
            entryMock.VerifySet(e => e.State = EntityState.Detached, Times.Once());
            _contextMock.Verify(m => m.SaveChangesAsync(default), Times.Once());
            response.Flag.Should().BeTrue();
            response.Message.Should().Be("Updated is updated successfully");
        }

        [Fact]
        public async Task UpdateAsync_ProductNotFound_ReturnsFailureResponse()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            _productsMock.Setup(m => m.FindAsync(1)).ReturnsAsync((Product)null);

            // Act
            var response = await _repository.UpdateAsync(product);

            // Assert
            _productsMock.Verify(m => m.Update(It.IsAny<Product>()), Times.Never());
            _contextMock.Verify(m => m.SaveChangesAsync(default), Times.Never());
            response.Flag.Should().BeFalse();
            response.Message.Should().Be("Test not found");
        }

        [Fact]
        public async Task DeleteAsync_ExistingProduct_ReturnsSuccessResponse()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            _productsMock.Setup(m => m.FindAsync(1)).ReturnsAsync(product);
            _productsMock.Setup(m => m.Remove(product));
            _contextMock.Setup(m => m.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var response = await _repository.DeleteAsync(product);

            // Assert
            _productsMock.Verify(m => m.Remove(product), Times.Once());
            _contextMock.Verify(m => m.SaveChangesAsync(default), Times.Once());
            response.Flag.Should().BeTrue();
            response.Message.Should().Be("Test is deleted successfully");
        }

        [Fact]
        public async Task DeleteAsync_ProductNotFound_ReturnsFailureResponse()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            _productsMock.Setup(m => m.FindAsync(1)).ReturnsAsync((Product)null);

            // Act
            var response = await _repository.DeleteAsync(product);

            // Assert
            _productsMock.Verify(m => m.Remove(It.IsAny<Product>()), Times.Never());
            _contextMock.Verify(m => m.SaveChangesAsync(default), Times.Never());
            response.Flag.Should().BeFalse();
            response.Message.Should().Be("Test not found");
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new() { Id = 1, Name = "Product 1", Quantity = 10, Price = 100m },
                new() { Id = 2, Name = "Product 2", Quantity = 20, Price = 200m }
            };
            _productsMock.Setup(m => m.AsNoTracking()).Returns(_productsMock.Object);
            _productsMock.Setup(m => m.ToListAsync(default)).ReturnsAsync(products);

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            result.Should().BeEquivalentTo(products);
        }

        [Fact]
        public async Task FindByIdAsync_Found_ReturnsProduct()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            _productsMock.Setup(m => m.FindAsync(1)).ReturnsAsync(product);

            // Act
            var result = await _repository.FindByIdAsync(1);

            // Assert
            result.Should().BeEquivalentTo(product);
        }

        [Fact]
        public async Task FindByIdAsync_NotFound_ReturnsNull()
        {
            // Arrange
            _productsMock.Setup(m => m.FindAsync(1)).ReturnsAsync((Product)null);

            // Act
            var result = await _repository.FindByIdAsync(1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetByAsync_Found_ReturnsProduct()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test", Quantity = 10, Price = 100m };
            Expression<Func<Product, bool>> predicate = p => p.Name == "Test";
            _productsMock.Setup(m => m.Where(predicate)).Returns(new List<Product> { product }.AsQueryable());
            _productsMock.Setup(m => m.FirstOrDefaultAsync(It.Is<Expression<Func<Product, bool>>>(expr => expr.Compile()(product)), default)).ReturnsAsync(product);

            // Act
            var result = await _repository.GetByAsync(predicate);

            // Assert
            result.Should().BeEquivalentTo(product);
        }

        [Fact]
        public async Task GetByAsync_NotFound_ReturnsNull()
        {
            // Arrange
            Expression<Func<Product, bool>> predicate = p => p.Name == "Test";
            _productsMock.Setup(m => m.Where(predicate)).Returns(new List<Product>().AsQueryable());
            _productsMock.Setup(m => m.FirstOrDefaultAsync(It.IsAny<Expression<Func<Product, bool>>>(), default)).ReturnsAsync((Product)null);

            // Act
            var result = await _repository.GetByAsync(predicate);

            // Assert
            result.Should().BeNull();
        }
    }
}