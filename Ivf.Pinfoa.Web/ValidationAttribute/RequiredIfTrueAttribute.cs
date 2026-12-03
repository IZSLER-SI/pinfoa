using System.ComponentModel.DataAnnotations;
using System.Reflection;

public class RequiredIfTrueAttribute : ValidationAttribute
{
    private readonly string _propertyName;

    public RequiredIfTrueAttribute(string propertyName)
    {
        _propertyName = propertyName;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var property = validationContext.ObjectType.GetProperty(_propertyName);
        if (property == null)
        {
            return new ValidationResult($"Unknown property: {_propertyName}");
        }

        var propertyValue = property.GetValue(validationContext.ObjectInstance, null);
        if (propertyValue is bool boolValue && boolValue)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult(ErrorMessage);
            }
        }

        return ValidationResult.Success;
    }
}