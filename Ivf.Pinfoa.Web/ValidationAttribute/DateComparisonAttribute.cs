using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Web.Models;

public class DateComparisonAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var model = (Step4ProgrammaFormativo)validationContext.ObjectInstance;

        if (model.InizioEvento >= model.FineEvento)
        {
            return new ValidationResult(ErrorMessage);
        }

        return ValidationResult.Success;
    }
}