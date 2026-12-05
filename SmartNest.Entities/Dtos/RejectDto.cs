using System.ComponentModel.DataAnnotations;

namespace SmartNest.Entities.Dtos;

public class RejectDto
{
    // Rule: when rejecting, the Admin must write a reason
    [Required(ErrorMessage = "A rejection reason is required."), StringLength(500)]
    public string Reason { get; set; } = string.Empty;
}
