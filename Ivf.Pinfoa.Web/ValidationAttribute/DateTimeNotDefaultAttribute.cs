using System.ComponentModel.DataAnnotations;

public class DateTimeNotDefaultAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is DateTime dateTime && dateTime == new DateTime())
        {
            return new ValidationResult(ErrorMessage);
        }

        return ValidationResult.Success;
    }
}