using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.Validators.Categories;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Categories
{
    /// <summary>
    /// Handler for <see cref="GetDetailCategoryQuery"/>
    /// </summary>
    public class GetDetailCategoryHandler : IRequestHandler<GetDetailCategoryQuery, Result<Category>>
    {
        /// <summary>
        /// Repository handle data access of <see cref="Category"/>>
        /// </summary>
        private readonly ICategorySqlRepository categoryRepository;

        /// <summary>
        /// Constructor of <see cref="GetDetailCategoryHandler"/>, inject needed dependency
        /// </summary>
        public GetDetailCategoryHandler(ICategorySqlRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }

        /// <summary>
        /// Handle <see cref="GetDetailCategoryQuery"/>, get <see cref="Category"/> from database with id provided in <see cref="GetDetailCategoryQuery"/>.
        /// Throw not found exception when <see cref="Category"/> with id was not found
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with founded <see cref="Category"/></returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="CustomException"></exception>>
        public async Task<Result<Category>> Handle(GetDetailCategoryQuery request, CancellationToken cancellationToken)
        {
            // Create validator and validate request 
            GetDetailCategoryValidator validator = new();
            validator.ValidateAndThrow(request);

            // Find category by id provided. If category not found will throw NotFoundException
            return await categoryRepository.FindByIdAsync((int)request.Id, false, cancellationToken);
        }
    }
}