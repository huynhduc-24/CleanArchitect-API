using _365Architect.Demo.Domain.Abstractions.Aggregates;
using _365Architect.Demo.Domain.Entities;
using System.Text.Json.Serialization;

public class Product : AggregateRoot<int>
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int CategoryId { get; set; }

    [JsonIgnore]
    public Category Category { get; set; }
}
