using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;
using _365Architect.Demo.Domain.Constants;

namespace _365Architect.Demo.Application.Validators.Categories
{
    /// <summary>
    /// Validator for <see cref="UpdateCategoryCommand"/>
    /// </summary>
    public class UpdateCategoryValidator : Validator<UpdateCategoryCommand>
    {
        /// <summary>
        /// Constructor of <see cref="UpdateCategoryValidator"/>, register validator rules for <see cref="UpdateCategoryCommand"/>
        /// </summary>
        public UpdateCategoryValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Id).NotNull().GreaterThan(0);
            RuleFor(x => x.Title)!.NotEmpty().MaxLength(CategoryConst.TITLE_MAX_LENGTH);
            RuleFor(x => x.Description)!.NotEmpty();
        }
    }
}