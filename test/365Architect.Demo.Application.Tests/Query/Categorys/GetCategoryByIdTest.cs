using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.UserCases.Categories;
using _365Architect.Demo.Application.Validators.Categories;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using Moq;

namespace _365Architect.Demo.Application.Tests.Query.Categories
{
    /// <summary>
    /// Test class for GetCategoryByIdQueryHandler.
    /// </summary>
    public class GetCategoryByIdTest
    {
        private readonly Mock<ICategorySqlRepository> mockCategoryRepository;
        private readonly GetDetailCategoryHandler handler;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCategoryByIdTest"/> class.
        /// </summary>
        public GetCategoryByIdTest()
        {
            mockCategoryRepository = new Mock<ICategorySqlRepository>();
            handler = new GetDetailCategoryHandler(mockCategoryRepository.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnCategory_When_Found()
        {
            // Arrange
            var category = new Category { Id = 1, Title = "Category 1" };
            mockCategoryRepository.Setup(r => r.FindByIdAsync(1, false, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);
            var query = new GetDetailCategoryQuery { Id = 1 };

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(category, result.Data);
        }

        [Fact]
        public async Task Handle_Should_ThrowException_When_Category_NotFound()
        {
            // Arrange
            mockCategoryRepository.Setup(r => r.FindByIdAsync(99, false, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new CustomException
                {
                    MessageCode = MsgCode.ERR_SAMPLE_ID_NOT_FOUND
                });
            var query = new GetDetailCategoryQuery { Id = 99 };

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
            var request = new GetDetailCategoryQuery
            {
                // Set invalid properties of CreateCategoryCommand here
            };

            var validator = new GetDetailCategoryValidator();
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