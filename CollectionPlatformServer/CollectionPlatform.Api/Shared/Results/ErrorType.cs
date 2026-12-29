namespace CollectionPlatform.Api.Shared.Results;

public enum ErrorType
{
    None = 0,
    Failure = 1,
    Validation = 2,
    Unauthorized = 3,
    Conflict = 4,
    NotFound = 5,
    Forbidden = 6
}
