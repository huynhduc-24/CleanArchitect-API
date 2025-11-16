using System.Data;
using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.Validators.Categories;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql.Base;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Categories
{
    /// <summary>
    /// Handler for <see cref="DeleteCategoryCommand"/>
    /// </summary>
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, Result<object>>
    {
        /// <summary>
        /// Repository handle data access of <see cref="Category"/>>
        /// </summary>
        private readonly ICategorySqlRepository categorySqlRepository;

        /// <summary>
        /// Unit of work to handle transaction
        /// </summary>
        private readonly ISqlUnitOfWork sqlUnitOfWork;

        /// <summary>
        /// Constructor of <see cref="DeleteCategoryHandler"/>, inject needed dependency
        /// </summary>
        public DeleteCategoryHandler(ICategorySqlRepository categorySqlRepository, ISqlUnitOfWork sqlUnitOfWork)
        {
            this.categorySqlRepository = categorySqlRepository;
            this.sqlUnitOfWork = sqlUnitOfWork;
        }

        /// <summary>
        /// Handle <see cref="DeleteCategoryCommand"/>, find existing <see cref="Category"/> base on id provided in <see cref="DeleteCategoryCommand"/>,
        /// delete founded <see cref="Category"/> and save to database
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with success status</returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="CustomException"></exception>
        public async Task<Result<object>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            // Create validator and validate request
            DeleteCategoryValidator validator = new();
            validator.ValidateAndThrow(request);

            // Find category base on id provided from database, if category was not found, throw not found exception.
            // Need tracking to delete category.
            Category category = await categorySqlRepository.FindByIdAsync((int)request.Id, true, cancellationToken);

            // Begin transaction
            using IDbTransaction transaction = await sqlUnitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // Marked category as Deleted state
                categorySqlRepository.Remove(category);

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