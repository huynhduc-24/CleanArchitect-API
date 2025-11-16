using _365Architect.Demo.Contract.Abstractions;

namespace _365Architect.Demo.Application.Requests.Products
{
    /// <summary>
    /// Request to delete product, contain product id
    /// </summary>
    public class UpdateProductCommand : ICommand
    {
        public int? Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
    }
}