namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

public sealed record GoogleIdentity(string Subject, string Email, bool EmailVerified);
