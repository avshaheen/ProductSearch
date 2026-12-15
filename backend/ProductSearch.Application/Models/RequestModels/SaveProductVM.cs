using System.ComponentModel.DataAnnotations;

namespace ProductSearch.Application.Models.RequestModels;

/// <summary>Body of POST api/products and PUT api/products/{id}.</summary>
public class SaveProductVM
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 1)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [StringLength(4000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 99_999_999)]
    public decimal Price { get; set; }
}
