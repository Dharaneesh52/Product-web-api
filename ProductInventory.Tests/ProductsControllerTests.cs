using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductInventory.Domain.Entities;
using ProductInventory.Services.Interface;
using ProductInventory.WebAPI.Controllers;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductInventory.Tests
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _serviceMock;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _serviceMock = new Mock<IProductService>();
            _controller = new ProductsController(_serviceMock.Object);
        }

        [Fact]
        public void Get_Returns_Ok_With_Product_List()
        {
            // Arrange
            _serviceMock.Setup(s => s.GetProducts())
                .Returns(new List<Product>());

            // Act
            var result = _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public void Add_Returns_Ok()
        {
            // Arrange
            var product = new Product { Name = "Keyboard", Price = 1200 };

            // Act
            var result = _controller.Create(product);

            // Assert
            Assert.IsType<OkResult>(result);
            _serviceMock.Verify(s => s.Create(product), Times.Once);
        }
    }
}
