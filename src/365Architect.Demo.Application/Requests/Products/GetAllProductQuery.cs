using _365Architect.Demo.Contract.Abstractions;
using _365Architect.Demo.Domain.Entities;

namespace _365Architect.Demo.Application.Requests.Products
{
    /// <summary>
    /// Request to get all existed <see cref="Product"/> from database, can limit records or skip a number of records
    /// </summary>
    public class GetAllProductQuery : IQuery<List<Product>>
    {
    }
}