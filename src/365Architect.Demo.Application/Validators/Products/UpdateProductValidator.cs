using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;
using _365Architect.Demo.Domain.Constants;

namespace _365Architect.Demo.Application.Validators.Products
{
    /// <summary>
    /// Validator for <see cref="UpdateProductCommand"/>
    /// </summary>
    public class UpdateProductValidator : Validator<UpdateProductCommand>
    {
        /// <summary>
        /// Constructor of <see cref="UpdateProductValidator"/>, register validator rules for <see cref="UpdateProductCommand"/>
        /// </summary>
        public UpdateProductValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Id).NotNull().GreaterThan(0);
            RuleFor(x => x.Title)!.NotEmpty().MaxLength(ProductConst.TITLE_MAX_LENGTH);
            RuleFor(x => x.Description)!.NotEmpty();
        }
    }
}