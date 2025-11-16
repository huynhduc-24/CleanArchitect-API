using System.Data;
using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.Validators.Categories;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql.Base;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Categories
{
    /// <summary>
    ///  Handler for <see cref="UpdateCategoryCommand"/>/ 
    /// </summary>
    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Result<object>>
    {
        /// <summary>
        /// Repository handle data access of <see cref="Category"/>> 
        /// </summary>
        private readonly ICategorySqlRepository categoryRepository;

        /// <summary>
        /// Unit of work to handle transaction
        /// </summary>
        private readonly ISqlUnitOfWork sqlUnitOfWork;

        /// <summary>
        /// Constructor of <see cref="UpdateCategoryHandler"/>, inject needed dependency
        /// </summary>
        public UpdateCategoryHandler(ICategorySqlRepository categoryRepository, ISqlUnitOfWork sqlUnitOfWork)
        {
            this.categoryRepository = categoryRepository;
            this.sqlUnitOfWork = sqlUnitOfWork;
        }

        /// <summary>
        /// Handle <see cref="UpdateCategoryCommand"/>, find existing <see cref="Category"/> base on id provided in <see cref="UpdateCategoryCommand"/>,
        /// update founded <see cref="Category"/> base on data provided in <see cref="UpdateCategoryCommand"/> and save to database
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with success status</returns>
        /// <exception cref="Exception"></exception>
        /// <exc/// <exception cref="CustomException"></exception>
        public async Task<Result<object>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            // Create validator and validate request
            UpdateCategoryValidator validator = new();
            validator.ValidateAndThrow(request);

            // Find category base on id provided from database, if category was not found, throw not found exception.
            // Need tracking to update category.
            Category category = await categoryRepository.FindByIdAsync((int)request.Id, true, cancellationToken);

            // Update category base on data provided in UpdateCategoryCommand request.
            // Keep category original data if request fields is null
            request.MapTo(category, true);

            // Begin transaction
            using IDbTransaction transaction = await sqlUnitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                // Mark category as Updated state
                categoryRepository.Update(category!);

                // Save category to database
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