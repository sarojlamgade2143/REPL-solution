using System.ComponentModel.DataAnnotations;

namespace REPL_solution.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        // 👇 Hierarchy support
        public int? ParentId { get; set; }

        public Category? Parent { get; set; }

        public ICollection<Category> Children { get; set; } = new List<Category>();
    }
}
