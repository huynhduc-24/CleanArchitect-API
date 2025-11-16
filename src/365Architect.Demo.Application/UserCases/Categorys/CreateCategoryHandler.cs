using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Application.Validators.Categories;
using _365Architect.Demo.Contract.Shared;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql.Base;
using _365Architect.Demo.Domain.Entities;
using MediatR;

namespace _365Architect.Demo.Application.UserCases.Categories
{
    /// <summary>
    /// Handler for <see cref="CreateCategoryCommand"/>
    /// </summary>
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Result<object>>
    {
        private readonly ICategorySqlRepository categoryRepository;
        private readonly ISqlUnitOfWork unitOfWork;

        public CreateCategoryHandler(ICategorySqlRepository categoryRepository, ISqlUnitOfWork unitOfWork)
        {
            this.categoryRepository = categoryRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<object>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            // validate request if validator exists
            var validator = new CreateCategoryValidator();
            validator.ValidateAndThrow(request);

            // build category entity
            var category = new Category
            {
                Title = request.Title ?? string.Empty,
                Description = request.Description,
                DueDate = request.DueDate ?? DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                // Add to repository
                categoryRepository.Add(category);

                // Save changes (will insert category)
                await unitOfWork.SaveChangesAsync(cancellationToken);

                return Result<object>.Ok();
            }
            catch (Exception ex)
            {
                // rethrow to be handled by global exception handler; include inner details
                throw new Exception($"Failed to create category: {ex.Message}", ex);
            }
        }
    }
}
