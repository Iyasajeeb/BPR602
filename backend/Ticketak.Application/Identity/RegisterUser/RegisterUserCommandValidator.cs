using FluentValidation;

namespace Ticketak.Application.Identity.Commands.RegisterUser;

public sealed class RegisterUserCommandValidator
    : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(command => command.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required.");

        RuleFor(command => command.Email)
            .EmailAddress()
            .When(command =>
                !string.IsNullOrWhiteSpace(command.Email));

        RuleFor(command => command)
            .Must(command =>
                !string.IsNullOrWhiteSpace(command.Email) ||
                !string.IsNullOrWhiteSpace(command.PhoneNumber))
            .WithMessage(
                "At least an email address or phone number is required.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[a-z]")
            .WithMessage("Password must contain a lowercase letter.")
            .Matches("[A-Z]")
            .WithMessage("Password must contain an uppercase letter.")
            .Matches("[0-9]")
            .WithMessage("Password must contain a digit.")
            .Matches("[^a-zA-Z0-9]")
            .WithMessage("Password must contain a special character.");
    }
}