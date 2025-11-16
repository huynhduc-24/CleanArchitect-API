using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.UserCases.Categories;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using Moq;

namespace _365Architect.Demo.Application.Tests.Query.Categories
{
    /// <summary>
    /// Test class for GetAllCategoryQueryHandler.
    /// </summary>
    public class GetAllCategoryTest
    {
        private readonly Mock<ICategorySqlRepository> mockCategoryRepository;
        private readonly GetAllCategoryHandler handler;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllCategoryTest"/> class.
        /// </summary>
        public GetAllCategoryTest()
        {
            mockCategoryRepository = new Mock<ICategorySqlRepository>();
            handler = new GetAllCategoryHandler(mockCategoryRepository.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnAllCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new() { Id = 1, Title = "Category 1" },
                new() { Id = 2, Title = "Category 2" }
            };
            mockCategoryRepository.Setup(repository => repository.FindAll(null, false)).Returns(categories.AsQueryable());
            var query = new GetAllCategoryQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Data.Count);
            Assert.Contains(result.Data, s => s.Id == 1 && s.Title == "Category 1");
            Assert.Contains(result.Data, s => s.Id == 2 && s.Title == "Category 2");
        }

        [Fact]
        public async Task Handle_Should_ReturnEmptyList_When_NoCategories()
        {
            // Arrange
            mockCategoryRepository.Setup(r => r.FindAll(null, false)).Returns(new List<Category>().AsQueryable());
            var query = new GetAllCategoryQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);
        }
    }
}