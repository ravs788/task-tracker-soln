using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.Tests.Extensions
{
    public static class TaskRequestExtensionMethods
    {
        public static List<ValidationResult> ValidateModel(this object model)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(model);

            Validator.TryValidateObject(model, validationContext, validationResults, true);

            return validationResults;
        }
    }
}