namespace CollectionPlatform.Api.Features.Account.EmailChangeRequest;

using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Auth.Email;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;
using System.Security.Claims;

public sealed class EmailChangeRequestHandler(
    UserManager<User> userManager,
    IEmailSender emailSender) : IScopedService
{
    public async Task<Result> HandleAsync(
        ClaimsPrincipal principal,
        EmailChangeRequestRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUser.GetRequiredUserAsync(principal, userManager);
        if (userResult.IsFailure) return userResult.Error!;

        var user = userResult.Value;
        var newEmail = request.Email.Trim();
        if (string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(request.Email)] = [EmailChangeRequestMessages.EmailUnchanged]
            });
        }

        var existingUser = await userManager.FindByEmailAsync(newEmail);
        if (existingUser is not null) return Error.Conflict(EmailChangeRequestMessages.EmailAlreadyInUse);

        if (await userManager.HasPasswordAsync(user))
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                return Error.Validation(new Dictionary<string, string[]>
                {
                    [nameof(request.CurrentPassword)] = [EmailChangeRequestMessages.CurrentPasswordRequired]
                });
            }

            var passwordValid = await userManager.CheckPasswordAsync(user, request.CurrentPassword);
            if (!passwordValid)
            {
                return Error.Validation(new Dictionary<string, string[]>
                {
                    [nameof(request.CurrentPassword)] = [EmailChangeRequestMessages.CurrentPasswordInvalid]
                });
            }
        }

        var token = await userManager.GenerateChangeEmailTokenAsync(user, newEmail);
        await emailSender.SendEmailChangeAsync(newEmail, token, cancellationToken);
        return Result.Success();
    }
}
