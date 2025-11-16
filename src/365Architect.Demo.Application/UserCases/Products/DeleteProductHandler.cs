using System.Data;
using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Application.Validators.Products;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql.Base;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Products
{
    /// <summary>
    /// Handler for <see cref="DeleteProductCommand"/>
    /// </summary>
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Result<object>>
    {
        /// <summary>
        /// Repository handle data access of <see cref="Product"/>>
        /// </summary>
        private readonly IProductSqlRepository productSqlRepository;

        /// <summary>
        /// Unit of work to handle transaction
        /// </summary>
        private readonly ISqlUnitOfWork sqlUnitOfWork;

        /// <summary>
        /// Constructor of <see cref="DeleteProductHandler"/>, inject needed dependency
        /// </summary>
        public DeleteProductHandler(IProductSqlRepository productSqlRepository, ISqlUnitOfWork sqlUnitOfWork)
        {
            this.productSqlRepository = productSqlRepository;
            this.sqlUnitOfWork = sqlUnitOfWork;
        }

        /// <summary>
        /// Handle <see cref="DeleteProductCommand"/>, find existing <see cref="Product"/> base on id provided in <see cref="DeleteProductCommand"/>,
        /// delete founded <see cref="Product"/> and save to database
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with success status</returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="CustomException"></exception>
        public async Task<Result<object>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            // Create validator and validate request
            DeleteProductValidator validator = new();
            validator.ValidateAndThrow(request);

            // Find product base on id provided from database, if product was not found, throw not found exception.
            // Need tracking to delete product.
            Product product = await productSqlRepository.FindByIdAsync((int)request.Id, true, cancellationToken);

            // Begin transaction
            using IDbTransaction transaction = await sqlUnitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // Marked product as Deleted state
                productSqlRepository.Remove(product);

                // Save changes to database
                await sqlUnitOfWork.SaveChangesAsync(cancellationToken);

                // Commit transaction
                transaction.Commit();

                // Return success result
                return Result<object>.Ok();
            }
            catch (Exception)
            {
                // Rollback transaction if any exception happened, then throw exception
                transaction.Rollback();
                throw;
            }
        }
    }
}