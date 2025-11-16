using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Categories
{
    /// <summary>
    /// Handler for <see cref="GetAllCategoryQuery"/>
    /// </summary>
    public class GetAllCategoryHandler : IRequestHandler<GetAllCategoryQuery, Result<List<Category>>>
    {
        /// <summary>
        /// Repository handle data access of <see cref="Category"/>>
        /// </summary>
        private readonly ICategorySqlRepository categoryRepository;

        /// <summary>
        /// Constructor of <see cref="GetAllCategoryHandler"/>, inject needed dependency
        /// </summary>
        public GetAllCategoryHandler(ICategorySqlRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }

        /// <summary>
        /// Handle <see cref="GetAllCategoryQuery"/>, get all categories in database, can skip a number of records and limit record taken
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with list of <see cref="Category"/></returns>
        /// <exception cref="Exception"></exception>
        public Task<Result<List<Category>>> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult<Result<List<Category>>>(categoryRepository.FindAll().ToList());
        }
    }
}