using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    string Password) : IRequest<Result<Guid>>;