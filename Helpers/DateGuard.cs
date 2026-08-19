

using System.ComponentModel.DataAnnotations;
public class CustomDateValidationAttribute : ValidationAttribute
{
    public CustomDateValidationAttribute()
    {
        ErrorMessage = "The date must be in the future.";
    }
    public override bool IsValid(object value)
    {
        if (value is DateTime dateValue)
        {
            return dateValue > DateTime.Now;
        }
        return false;
    }
}
