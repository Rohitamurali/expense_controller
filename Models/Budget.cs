using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace net_project.Models
{
    public class Budget
    {
        [Key]
        public int BudgetId { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Monthly limit is required.")]
        [Range(0.01, 999999999, ErrorMessage = "Limit must be greater than zero.")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Monthly Limit")]
        public decimal MonthlyLimit { get; set; }

        [Required(ErrorMessage = "Month & Year is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Budget Month")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM}")]
        public DateTime MonthYear { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        [StringLength(250, ErrorMessage = "Notes cannot exceed 250 characters.")]
        public string? Notes { get; set; }
    }
}
