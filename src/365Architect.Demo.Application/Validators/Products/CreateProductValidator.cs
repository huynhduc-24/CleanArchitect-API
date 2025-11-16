using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;
using _365Architect.Demo.Domain.Constants;

namespace _365Architect.Demo.Application.Validators.Products
{
    /// <summary>
    /// Validator for <see cref="CreateProductCommand"/>
    /// </summary>
    public class CreateProductValidator : Validator<CreateProductCommand>
    {
        /// <summary>
        /// Constructor of <see cref="CreateProductValidator"/>, register validator rules for <see cref="CreateProductCommand"/>
        /// </summary>
        public CreateProductValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Title).NotNull()!.NotEmpty().MaxLength(ProductConst.TITLE_MAX_LENGTH);
            RuleFor(x => x.Description).NotNull()!.NotEmpty();
            RuleFor(x => x.DueDate).NotNull();
        }
    }
}