using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Application.UserCases.Products;
using _365Architect.Demo.Application.Validators.Products;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using Moq;

namespace _365Architect.Demo.Application.Tests.Query.Products
{
    /// <summary>
    /// Test class for GetProductByIdQueryHandler.
    /// </summary>
    public class GetProductByIdTest
    {
        private readonly Mock<IProductSqlRepository> mockProductRepository;
        private readonly GetDetailProductHandler handler;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetProductByIdTest"/> class.
        /// </summary>
        public GetProductByIdTest()
        {
            mockProductRepository = new Mock<IProductSqlRepository>();
            handler = new GetDetailProductHandler(mockProductRepository.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnProduct_When_Found()
        {
            // Arrange
            var product = new Product { Id = 1, Title = "Product 1" };
            mockProductRepository.Setup(r => r.FindByIdAsync(1, false, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            var query = new GetDetailProductQuery { Id = 1 };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(product, result.Data);
        }

        [Fact]
        public async Task Handle_Should_ThrowException_When_Product_NotFound()
        {
            // Arrange
            mockProductRepository.Setup(r => r.FindByIdAsync(99, false, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new CustomException
                {
                    MessageCode = MsgCode.ERR_SAMPLE_ID_NOT_FOUND
                });
            var query = new GetDetailProductQuery { Id = 99 };

            // Act
            Func<Task> act = async () => await handler.Handle(query, CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<CustomException>(act);
            try
            {
                await handler.Handle(query, CancellationToken.None);
            }
            catch (CustomException e)
            {
                Assert.Equal(MsgCode.ERR_SAMPLE_ID_NOT_FOUND, e.MessageCode);
            }
        }

        [Fact]
        public Task Handle_Should_ThrowException_When_Request_Invalid()
        {
            // Arrange
            var request = new GetDetailProductQuery
            {
                // Set invalid properties of CreateProductCommand here
            };

            var validator = new GetDetailProductValidator();
            Assert.Throws<CustomException>(() => validator.ValidateAndThrow(request));

            // Act & Assert
            try
            {
                validator.ValidateAndThrow(request);
            }
            catch (CustomException e)
            {
                Assert.Equal(MsgCode.ERR_SAMPLE_INVALID, e.MessageCode);
            }
            return Task.CompletedTask;
        }
    }
}