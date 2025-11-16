using _365Architect.Demo.Contract.Abstractions;

namespace _365Architect.Demo.Application.Requests.Categories
{
    /// <summary>
    /// Request to delete category, contain category id
    /// </summary>
    public class UpdateCategoryCommand : ICommand
    {
        public int? Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
    }
}