using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.Commands.LoginUser;

public sealed record LoginUserCommand(
    string Identifier,
    string Password,
    string? DeviceName = null,
    string? UserAgent = null,
    string? IpAddress = null)
    : IRequest<Result<LoginUserResult>>;