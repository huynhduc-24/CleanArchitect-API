using _365Architect.Demo.Contract.Abstractions;
using _365Architect.Demo.Domain.Entities;

namespace _365Architect.Demo.Application.Requests.Products
{
    /// <summary>
    /// Request to get existed <see cref="Product"/> by id from database
    /// </summary>
    public record GetDetailProductQuery : IQuery<Product>
    {
        public int? Id { get; set; }
    }
}