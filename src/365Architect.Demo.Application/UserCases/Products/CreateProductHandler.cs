using System.Data;
using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Application.Validators.Products;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql.Base;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Products
{
    /// <summary>
    /// Hand/// Handler for <see cref="CreateProductCommand"/>/ </summary>
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<object>>
    {
        /// <summary>
        /// Repo/// Repository handle data access of <see cref="Product"/>>  /// </summary>
        private readonly IProductSqlRepository productSqlRepository;

        /// <summary>
        /// Unit of work to handle transaction
        /// </summary>
        private readonly ISqlUnitOfWork sqlUnitOfWork;

        /// <summary>
        /// Constructor of <see cref="CreateProductHandler"/>, inject needed dependency
        /// </summary>
        public CreateProductHandler(IProductSqlRepository productSqlRepository, ISqlUnitOfWork sqlUnitOfWork)
        {
            this.productSqlRepository = productSqlRepository;
            this.sqlUnitOfWork = sqlUnitOfWork;
        }

        /// <summary>
        /// Handle <see cref="CreateProductCommand"/>, create new <see cref="Product"/> base on data <see cref="CreateProductCommand"/>
        /// and save to database
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with success status</returns>
        /// <exception cref="Exception"></exception>
        public async Task<Result<object>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            // Create validator and validate request
            CreateProductValidator validator = new();
            validator.ValidateAndThrow(request);

            // Create new product from request
            Product? product = request.MapTo<Product>();

            // Begin transaction
            using IDbTransaction transaction = await sqlUnitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                // Marked product as Created state
                productSqlRepository.Add(product);

                // Save data to database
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