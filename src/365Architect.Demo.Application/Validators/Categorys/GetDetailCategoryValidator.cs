using _365Architect.Demo.Application.Requests.Categories;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;

namespace _365Architect.Demo.Application.Validators.Categories
{
    /// <summary>
    /// Validator for <see cref="GetDetailCategoryQuery"/>
    /// </summary>
    public class GetDetailCategoryValidator : Validator<GetDetailCategoryQuery>
    {
        /// <summary>
        /// Constructor of <see cref="GetDetailCategoryValidator"/>, register validator rules for <see cref="GetDetailCategoryQuery"/>
        /// </summary>
        public GetDetailCategoryValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Id).NotNull().GreaterThan(0);
        }
    }
}