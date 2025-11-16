using _365Architect.Demo.Contract.Shared;
using MediatR;

public class CreateProductCommand : IRequest<Result<object>>
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public int CategoryId { get; set; }  
}