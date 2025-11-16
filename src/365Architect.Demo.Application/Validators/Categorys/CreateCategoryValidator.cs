using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;
using _365Architect.Demo.Domain.Constants;

namespace _365Architect.Demo.Application.Validators.Categories
{
    /// <summary>
    /// Validator for <see cref="CreateCategoryCommand"/>
    /// </summary>
    public class CreateCategoryValidator : Validator<CreateCategoryCommand>
    {
        /// <summary>
        /// Constructor of <see cref="CreateCategoryValidator"/>, register validator rules for <see cref="CreateCategoryCommand"/>
        /// </summary>
        public CreateCategoryValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Title).NotNull()!.NotEmpty().MaxLength(CategoryConst.TITLE_MAX_LENGTH);
            RuleFor(x => x.Description).NotNull()!.NotEmpty();
            RuleFor(x => x.DueDate).NotNull();
        }
    }
}