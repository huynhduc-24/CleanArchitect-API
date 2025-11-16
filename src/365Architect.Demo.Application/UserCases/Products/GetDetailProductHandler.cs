using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Application.Validators.Products;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Products
{
    /// <summary>
    /// Handler for <see cref="GetDetailProductQuery"/>
    /// </summary>
    public class GetDetailProductHandler : IRequestHandler<GetDetailProductQuery, Result<Product>>
    {
        /// <summary>
        /// Repository handle data access of <see cref="Product"/>>
        /// </summary>
        private readonly IProductSqlRepository productRepository;

        /// <summary>
        /// Constructor of <see cref="GetDetailProductHandler"/>, inject needed dependency
        /// </summary>
        public GetDetailProductHandler(IProductSqlRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        /// <summary>
        /// Handle <see cref="GetDetailProductQuery"/>, get <see cref="Product"/> from database with id provided in <see cref="GetDetailProductQuery"/>.
        /// Throw not found exception when <see cref="Product"/> with id was not found
        /// </summary>
        /// <param name="request">Request to handle</param>
        /// <param name="cancellationToken"></param>
        /// <returns><see cref="Result{TModel}"/> with founded <see cref="Product"/></returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="CustomException"></exception>>
        public async Task<Result<Product>> Handle(GetDetailProductQuery request, CancellationToken cancellationToken)
        {
            // Create validator and validate request 
            GetDetailProductValidator validator = new();
            validator.ValidateAndThrow(request);

            // Find product by id provided. If product not found will throw NotFoundException
            return await productRepository.FindByIdAsync((int)request.Id, false, cancellationToken);
        }
    }
}