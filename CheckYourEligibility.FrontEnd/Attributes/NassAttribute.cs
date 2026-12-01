using System.ComponentModel.DataAnnotations;
using CheckYourEligibility.API.Domain.Validation;
using CheckYourEligibility.FrontEnd.Domain.Constants.ErrorMessages;
using CheckYourEligibility.FrontEnd.Models;

namespace CheckYourEligibility.FrontEnd.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class NassAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var model = (Parent)validationContext.ObjectInstance;

        if (model.IsNassSelected != true)
        {
            return ValidationResult.Success;
        }

        if (value is null || value is string { Length: 0 })
        {
            return new ValidationResult(ValidationMessages.RequiredNASS);
        }

        return value is string nass && DataValidation.BeAValidNass(nass)
            ? ValidationResult.Success
            : new ValidationResult(ValidationMessages.InvalidNASS);
    }
}