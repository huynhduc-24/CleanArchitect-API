using _365Architect.Demo.Contract.Abstractions;
using _365Architect.Demo.Domain.Entities;

namespace _365Architect.Demo.Application.Requests.Categories
{
    /// <summary>
    /// Request to get existed <see cref="Category"/> by id from database
    /// </summary>
    public record GetDetailCategoryQuery : IQuery<Category>
    {
        public int? Id { get; set; }
    }
}