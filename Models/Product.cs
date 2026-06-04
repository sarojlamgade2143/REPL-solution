using System.ComponentModel.DataAnnotations;

namespace REPL_solution.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        public string ? ImagePath { get; set; } = null;
    }
}
