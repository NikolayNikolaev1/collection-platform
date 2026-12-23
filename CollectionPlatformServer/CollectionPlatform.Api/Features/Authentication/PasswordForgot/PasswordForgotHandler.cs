namespace CollectionPlatform.Api.Features.Authentication.PasswordForgot;

using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;

public sealed class PasswordForgotHandler(
    UserManager<User> userManager,
    IEmailSender emailSender) : IScopedService
{
    public const string GenericMessage =
        "If an account exists for that email, password reset instructions have been sent.";

    // TODO (For developer, not for AI assistant): When implementing in FE, remove PasswordForgotResult response and leave as 204 no content. Leave it like this for now.
    public async Task<Result<PasswordForgotResult>> HandleAsync(
        PasswordForgotRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is not null)
        {
            var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
            await emailSender.SendPasswordResetAsync(request.Email, resetToken, cancellationToken);
        }

        return Result.Success(new PasswordForgotResult(GenericMessage));
    }
}
