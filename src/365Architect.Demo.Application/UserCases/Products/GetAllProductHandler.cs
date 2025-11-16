using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Products
{
    /// <summary>
    /// Handler for <see cref="GetAllProductQuery"/>
    /// </summary>
    public class GetAllProductHandler : IRequestHandler<GetAllProductQuery, Result<List<Product>>>
    {
        /// <summary>
        /// Repository handle data access of <see cref="Product"/>>
        /// </summary>
        private readonly IProductSqlRepository productRepository;

        /// <summary>
        /// Constructor of <see cref="GetAllProductHandler"/>, inject needed dependency
        /// </summary>
        public GetAllProductHandler(IProductSqlRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        /// <summary>
        /// Handle <see cref="GetAllProductQuery"/>, get all products in database, can skip a number of records and limit record taken
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with list of <see cref="Product"/></returns>
        /// <exception cref="Exception"></exception>
        public Task<Result<List<Product>>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult<Result<List<Product>>>(productRepository.FindAll().ToList());
        }
    }
}