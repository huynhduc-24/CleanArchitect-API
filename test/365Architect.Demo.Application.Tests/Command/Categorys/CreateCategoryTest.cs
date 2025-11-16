using System.Data;
using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.UserCases.Categories;
using _365Architect.Demo.Application.Validators.Categories;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql.Base;
using _365Architect.Demo.Domain.Entities;
using Moq;

namespace _365Architect.Demo.Application.Tests.Command.Categories
{
    /// <summary>
    /// Test class for creating Category entities.
    /// </summary>
    public class CreateCategoryTest
    {
        private readonly Mock<ICategorySqlRepository> mockCategorySqlRepository;
        private readonly Mock<ISqlUnitOfWork> mockSqlUnitOfWork;
        private readonly CreateCategoryHandler handler;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCategoryTest"/> class.
        /// </summary>
        public CreateCategoryTest()
        {
            mockCategorySqlRepository = new Mock<ICategorySqlRepository>();
            mockSqlUnitOfWork = new Mock<ISqlUnitOfWork>();
            handler = new CreateCategoryHandler(mockCategorySqlRepository.Object, mockSqlUnitOfWork.Object);
        }

        [Fact]
        public async Task Handle_ValidRequest_ReturnsSuccessResult()
        {
            // Arrange
            var request = new CreateCategoryCommand
            {
                Title = "test",
                DueDate = DateTime.Today,
                Description = "test"
            };

            var mockTransaction = new Mock<IDbTransaction>();
            mockSqlUnitOfWork
                .Setup(uow => uow.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockTransaction.Object);

            mockCategorySqlRepository
                .Setup(repo => repo.Add(It.IsAny<Category>()));

            mockSqlUnitOfWork
                .Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(It.IsAny<int>());

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            mockCategorySqlRepository.Verify(repo => repo.Add(It.IsAny<Category>()), Times.Once);
            mockSqlUnitOfWork.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            mockTransaction.Verify(t => t.Commit(), Times.Once);
            mockTransaction.Verify(t => t.Rollback(), Times.Never);
        }

        [Fact]
        public async Task Handle_RepositoryThrowsException_TransactionRollsBack()
        {
            // Arrange
            var request = new CreateCategoryCommand
            {
                Title = "test",
                DueDate = DateTime.Today,
                Description = "test"
            };

            var mockTransaction = new Mock<IDbTransaction>();
            mockSqlUnitOfWork
                .Setup(uow => uow.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockTransaction.Object);

            mockCategorySqlRepository
                .Setup(repo => repo.Add(It.IsAny<Category>()))
                .Throws(new Exception());

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => handler.Handle(request, CancellationToken.None));
            mockTransaction.Verify(t => t.Rollback(), Times.Once);
            mockTransaction.Verify(t => t.Commit(), Times.Never);
        }

        [Fact]
        public Task Handle_InvalidRequest_ThrowsValidationException()
        {
            // Arrange
            var request = new CreateCategoryCommand
            {
                // Set invalid properties of CreateCategoryCommand here
            };

            var validator = new CreateCategoryValidator();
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