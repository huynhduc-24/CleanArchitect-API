using _365Architect.Demo.Application.Requests.Products;
using _365Architect.Demo.Contract.DependencyInjection.Extensions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Validators;

namespace _365Architect.Demo.Application.Validators.Products
{
    /// <summary>
    /// Validator for <see cref="DeleteProductCommand"/>
    /// </summary>
    public class DeleteProductValidator : Validator<DeleteProductCommand>
    {
        /// <summary>
        /// Constructor of <see cref="DeleteProductValidator"/>, register validator rules for <see cref="DeleteProductCommand"/>
        /// </summary>
        public DeleteProductValidator()
        {
            WithValidator(MsgCode.ERR_SAMPLE_INVALID);
            RuleFor(x => x.Id).NotNull().GreaterThan(0);
        }
    }
}