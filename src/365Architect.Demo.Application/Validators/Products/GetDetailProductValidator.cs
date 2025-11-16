using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;

namespace _365Architect.Demo.Application.Validators.Products
{
    /// <summary>
    /// Validator for <see cref="GetDetailProductQuery"/>
    /// </summary>
    public class GetDetailProductValidator : Validator<GetDetailProductQuery>
    {
        /// <summary>
        /// Constructor of <see cref="GetDetailProductValidator"/>, register validator rules for <see cref="GetDetailProductQuery"/>
        /// </summary>
        public GetDetailProductValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Id).NotNull().GreaterThan(0);
        }
    }
}