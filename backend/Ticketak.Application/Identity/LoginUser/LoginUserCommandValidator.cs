using FluentValidation;

namespace Ticketak.Application.Identity.Commands.LoginUser;

public sealed class LoginUserCommandValidator
    : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(command => command.Identifier)
            .NotEmpty()
            .WithMessage("Email address or phone number is required.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}