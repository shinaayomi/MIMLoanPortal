using System.ComponentModel.DataAnnotations;

namespace LoanApplicationPortal.Validation
{
  public class MinimumAgeAttribute : ValidationAttribute
  {
    private readonly int _minimumAge;

    public MinimumAgeAttribute(int minimumAge)
    {
      _minimumAge = minimumAge;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
      if (value is DateTime dateOfBirth)
      {
        if (dateOfBirth.AddYears(_minimumAge) > DateTime.Today)
        {
          return new ValidationResult($"Must be at least {_minimumAge} years old.");
        }
      }

      return ValidationResult.Success;
    }
  }
}