namespace CollectionPlatform.Api.Shared.Auth;

using Shared.Results;
using System.ComponentModel.DataAnnotations;

public static class RequestValidation
{
    public static Dictionary<string, string[]>? Validate<T>(T request)
        where T : notnull
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);

        if (Validator.TryValidateObject(request, context, results, validateAllProperties: true)) return null;

        return results
            .GroupBy(result => result.MemberNames.FirstOrDefault() ?? string.Empty)
            .ToDictionary(
                group => group.Key,
                group => group.Select(result => result.ErrorMessage ?? ErrorMessages.InvalidValue).ToArray());
    }
}
