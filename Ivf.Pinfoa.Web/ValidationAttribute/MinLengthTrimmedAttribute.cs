using System.ComponentModel.DataAnnotations;

public class MinLengthTrimmedAttribute : ValidationAttribute
{
    private readonly int _minLength;

    public MinLengthTrimmedAttribute(int minLength)
    {
        _minLength = minLength;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is string strValue && strValue.Trim().Length < _minLength)
        {
            return new ValidationResult(ErrorMessage);
        }

        return ValidationResult.Success;
    }
}