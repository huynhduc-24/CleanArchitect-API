using _365Architect.Demo.Domain.Abstractions.Aggregates;
using System.Collections.Generic;

namespace _365Architect.Demo.Domain.Entities
{
    public class Category : AggregateRoot<int>
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // 🔹 Mối quan hệ 1-nhiều: 1 Category có nhiều Product
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
