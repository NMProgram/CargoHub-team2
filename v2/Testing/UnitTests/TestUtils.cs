namespace UnitTests;

using System.ComponentModel.DataAnnotations;

public static class TestUtils
{
    public static IList<ValidationResult> Validate<TRequest>(TRequest request)
    where TRequest : notnull
    {
        IList<ValidationResult> results = [];
        ValidationContext context = new ValidationContext(instance: request, serviceProvider: null, items: null);
        Validator.TryValidateObject(request, context, results, validateAllProperties: true);
        if (request is IValidatableObject validatable)
        {
            validatable.Validate(context);
        }

        return results;
    }
}