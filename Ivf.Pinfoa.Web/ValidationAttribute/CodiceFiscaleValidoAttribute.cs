using Ivf.Pinfoa.Web.Utility;

namespace Ivf.Pinfoa.Web.ValidationAttribute;

public class CodiceFiscaleValidoAttribute : System.ComponentModel.DataAnnotations.ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        // Se il valore è null o stringa vuota/whitespace, considera valido
        // (usa [Required] per rendere il campo obbligatorio)
        if (value == null || (value is string s && string.IsNullOrWhiteSpace(s)))
            return true;

        if (value is string cf)
        {
            return CodiceFiscaleUtils.ControlloFormaleOk(cf);
        }

        return false;
    }
}


