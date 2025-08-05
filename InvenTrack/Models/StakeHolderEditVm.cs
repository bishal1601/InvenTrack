using System.ComponentModel.DataAnnotations;
using InvenTrack.Entity;

namespace InvenTrack.Models;

public class StakeHolderEditVm
{
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    [StringLength(9, MinimumLength = 9, ErrorMessage = "VAT number must be exactly 9 digits")]
    [RegularExpression(@"^\d{9}$", ErrorMessage = "VAT number must contain only digits")]
    public string? VatNo { get; set; }

    public string? Address { get; set; }

    [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits")]
    public string? PhoneNumber { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string? Email { get; set; }

    public StakeHolderType Type { get; set; }

    public bool IsActive { get; set; } = true;
}