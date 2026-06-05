using FeeManagerDomain.Students;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerWeb.Validators
{
    /// <summary>
    /// Custom validation attribute that requires Notes when Reason is Suspended or Expelled
    /// </summary>
    public class RequiredNotesForReasonAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Get the Reason property from the model
            var reasonProperty = validationContext.ObjectType.GetProperty("Reason");
            if (reasonProperty == null)
            {
                return ValidationResult.Success;
            }

            var reason = (StudentInactiveReason?)reasonProperty.GetValue(validationContext.ObjectInstance);
            var notes = value as string;

            // Check if notes are required for this reason
            if ((reason == StudentInactiveReason.Suspended || reason == StudentInactiveReason.Expelled || reason == StudentInactiveReason.Other) 
                && string.IsNullOrWhiteSpace(notes))
            {
                return new ValidationResult(
                    $"Detailed notes are required when the reason is {reason}.",
                    new[] { validationContext.MemberName ?? "Notes" }
                );
            }

            return ValidationResult.Success;
        }
    }
}
