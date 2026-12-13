using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "1", "500000", ParseLimitsInInvariantCulture = true)]
    [Precision(18, 2)]
    public decimal Price { get; set; }
}
