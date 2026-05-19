using System.ComponentModel.DataAnnotations;

namespace APBD_REST_WEB_API.DTOs;

public class CreatePCRequest
{
    [Required] [MaxLength(50)] public string Name { get; set; } = null!;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Weight must be positive.")]
    public double Weight { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Warranty must be non-negative.")]
    public int Warranty { get; set; }

    [Required] public DateTime CreatedAt { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be non-negative.")]
    public int Stock { get; set; }
}