using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.RefreshToken
{
    public sealed record RefreshTokenCommand(
    string RefreshToken)
    : IRequest<Result<RefreshTokenResult>>;
}
