using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Application.UserCases.Products;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using Moq;

namespace _365Architect.Demo.Application.Tests.Query.Products
{
    /// <summary>
    /// Test class for GetAllProductQueryHandler.
    /// </summary>
    public class GetAllProductTest
    {
        private readonly Mock<IProductSqlRepository> mockProductRepository;
        private readonly GetAllProductHandler handler;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllProductTest"/> class.
        /// </summary>
        public GetAllProductTest()
        {
            mockProductRepository = new Mock<IProductSqlRepository>();
            handler = new GetAllProductHandler(mockProductRepository.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnAllProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new() { Id = 1, Title = "Product 1" },
                new() { Id = 2, Title = "Product 2" }
            };
            mockProductRepository.Setup(repository => repository.FindAll(null, false)).Returns(products.AsQueryable());
            var query = new GetAllProductQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Data.Count);
            Assert.Contains(result.Data, s => s.Id == 1 && s.Title == "Product 1");
            Assert.Contains(result.Data, s => s.Id == 2 && s.Title == "Product 2");
        }

        [Fact]
        public async Task Handle_Should_ReturnEmptyList_When_NoProducts()
        {
            // Arrange
            mockProductRepository.Setup(r => r.FindAll(null, false)).Returns(new List<Product>().AsQueryable());
            var query = new GetAllProductQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);
        }
    }
}