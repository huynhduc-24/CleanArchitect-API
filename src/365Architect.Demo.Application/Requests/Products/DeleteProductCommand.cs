using _365Architect.Demo.Contract.Abstractions;

namespace _365Architect.Demo.Application.Requests.Products
{
    /// <summary>
    /// Request to delete product, contain product id
    /// </summary>
    public class DeleteProductCommand : ICommand
    {
        public int? Id { get; set; }
    }
}