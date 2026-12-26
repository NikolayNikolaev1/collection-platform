namespace CollectionPlatform.Api.Features.Authentication.UserRegister;

using CollectionPlatform.Api.Shared.Auth.Email;
using CollectionPlatform.Api.Shared.Auth.Session;
using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;

public sealed class UserRegisterHandler(
    UserManager<User> userManager,
    AuthSessionService authSessionService,
    IEmailSender emailSender) : IScopedService
{
    public async Task<Result<AuthTokensResponse>> HandleAsync(
        UserRegisterRequest request,
        CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null) return Error.Conflict(UserRegisterMessages.EmailAlreadyInUse);

        var user = new User
        {
            UserName = request.Email,
            Email = request.Email
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var isDuplicateEmail = createResult.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName");
            if (isDuplicateEmail) return Error.Conflict(UserRegisterMessages.EmailAlreadyInUse);

            var errors = createResult.Errors
                .GroupBy(error => nameof(request.Password))
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray());

            return Error.Validation(errors);
        }

        await emailSender.SendWelcomeAsync(request.Email, cancellationToken);
        return await authSessionService.IssueAsync(user, cancellationToken);
    }
}
