using System.ComponentModel.DataAnnotations;
using LoanApplicationPortal.Validation;

namespace LoanApplicationPortal.Models
{
  public class LoanApplication
  {
    public int Id { get; set; }

    [Required, StringLength(20, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 20 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of Birth is required")]
    [MinimumAge(18, ErrorMessage = "Must be at least 18 years old")]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;

    public bool IsHomeOwner { get; set; }

    [Required(ErrorMessage = "Loan amount is required")]
    [Range(20000, 50000, ErrorMessage = "Loan amount must be between NGN20,000 and NGN50,000")]
    public decimal LoanAmount { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.InProgress;

    public DateTime SubmissionDate { get; set; } = DateTime.Now;
  }

  public enum ApplicationStatus
  {
    InProgress,
    Approved,
    Declined
  }
}