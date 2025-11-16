using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;

namespace _365Architect.Demo.Application.Validators.Categories
{
    /// <summary>
    /// Validator for <see cref="DeleteCategoryCommand"/>
    /// </summary>
    public class DeleteCategoryValidator : Validator<DeleteCategoryCommand>
    {
        /// <summary>
        /// Constructor of <see cref="DeleteCategoryValidator"/>, register validator rules for <see cref="DeleteCategoryCommand"/>
        /// </summary>
        public DeleteCategoryValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Id).NotNull().GreaterThan(0);
        }
    }
}