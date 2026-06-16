using System.ComponentModel.DataAnnotations;

namespace net_project.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(50, ErrorMessage = "Category name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Icon { get; set; } = "fa-tags"; // FontAwesome icon class name

        [StringLength(20)]
        public string? Color { get; set; } = "#6c757d"; // Hex color value

        [Range(0, 999999999, ErrorMessage = "Budget limit must be a positive number.")]
        [Display(Name = "Default Budget Limit")]
        public decimal BudgetLimit { get; set; } = 0.00m;

        // Navigation properties
        public ICollection<Expense>? Expenses { get; set; }
        public ICollection<Budget>? Budgets { get; set; }
    }
}
