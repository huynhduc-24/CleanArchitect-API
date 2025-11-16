using _365Architect.Demo.Contract.Abstractions;

namespace _365Architect.Demo.Application.Requests.Categories
{
    /// <summary>
    /// Request to create category, contain title, description and due date
    /// </summary>
    public class CreateCategoryCommand : ICommand
    {
        public string? Title { get; set; }
        public string? Description { get; set; } = null;
        public DateTime? DueDate { get; set; }
    }
}