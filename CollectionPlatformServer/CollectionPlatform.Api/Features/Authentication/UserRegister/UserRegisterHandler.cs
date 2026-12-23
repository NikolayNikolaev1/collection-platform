namespace CollectionPlatform.Api.Features.Authentication.UserRegister;

using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;

public sealed class UserRegisterHandler(
    UserManager<User> userManager,
    AuthSessionService authSessionService) : IScopedService
{
    public async Task<Result<AuthTokensResponse>> HandleAsync(
        UserRegisterRequest request,
        CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null) return Error.Conflict(UserRegisterMessages.AccountCreationFailed);

        var user = new User
        {
            UserName = request.Email,
            Email = request.Email
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var isDuplicateEmail = createResult.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName");
            if (isDuplicateEmail) return Error.Conflict(UserRegisterMessages.AccountCreationFailed);

            var errors = createResult.Errors
                .GroupBy(error => nameof(request.Password))
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray());

            return Error.Validation(errors);
        }

        return await authSessionService.IssueAsync(user, cancellationToken);
    }
}
