namespace CollectionPlatform.Api.Features.Authentication.PasswordForgot;

using CollectionPlatform.Api.Shared.Auth.Email;
using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;

public sealed class PasswordForgotHandler(
    UserManager<User> userManager,
    IEmailSender emailSender) : IScopedService
{
    public async Task<Result> HandleAsync(
        PasswordForgotRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is not null)
        {
            var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
            await emailSender.SendPasswordResetAsync(request.Email, resetToken, cancellationToken);
        }

        return Result.Success();
    }
}
