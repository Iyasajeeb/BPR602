using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.ChangePassword;

public sealed record ChangePasswordCommand(
    Guid UserId,
    string CurrentPassword,
    string NewPassword)
    : IRequest<Result>;