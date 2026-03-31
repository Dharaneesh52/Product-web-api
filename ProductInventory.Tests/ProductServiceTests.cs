using Moq;
using ProductInventory.DAL.Interfaces;
using ProductInventory.Domain.Entities;
using ProductInventory.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductInventory.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repoMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repoMock = new Mock<IProductRepository>();
            _service = new ProductService(_repoMock.Object);
        }

        [Fact]
        public void GetProducts_Returns_All_Products()
        {
            // Arrange
            var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 80000 }
        };

            _repoMock.Setup(r => r.GetAll()).Returns(products);

            // Act
            var result = _service.GetProducts();

            // Assert
            Assert.Single(result);
            Assert.Equal("Laptop", result.First().Name);
        }

        [Fact]
        public void AddProduct_Calls_Repository_Add()
        {
            // Arrange
            var product = new Product { Name = "Mouse", Price = 500 };

            // Act
            _service.Create(product);

            // Assert
            _repoMock.Verify(r => r.Add(product), Times.Once);
        }
    }
}
