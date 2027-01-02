using MediatR;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Ticketak.API.Authentication;
using Ticketak.API.Security;
using Ticketak.Application.Identity.ChangePassword;
using Ticketak.Application.Identity.Commands.LoginUser;
using Ticketak.Application.Identity.Commands.RegisterUser;
using Ticketak.Application.Identity.DeactivateAccount;
using Ticketak.Application.Identity.GetCurrentUser;
using Ticketak.Application.Identity.LogoutUser;
using Ticketak.Application.Identity.RefreshToken;
using Ticketak.Application.Identity.UpdateProfile;
using Ticketak.Contracts.Identity.Login;
using Ticketak.Contracts.Identity.Profile;
using Ticketak.Contracts.Identity.Register;
using Ticketak.Domain.Common.Results;

namespace Ticketak.API.Controllers;

[ApiController]
[Route("api/v1/identity")]
public sealed class IdentityController(
    ISender sender,
    IAntiforgery antiforgery) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(IdentityRateLimitPolicies.Register)]
    [ProducesResponseType(
        typeof(RegisterUserResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterUserResponse>> Register(
        RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RegisterUserCommand(
            request.DisplayName,
            request.Email,
            request.PhoneNumber,
            request.Password);

        var result = await sender.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return MapErrors<RegisterUserResponse>(result.Errors);

        var response = new RegisterUserResponse(result.Value);

        return StatusCode(
            StatusCodes.Status201Created,
            response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(IdentityRateLimitPolicies.Login)]
    [ProducesResponseType(
        typeof(LoginUserResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoginUserResponse>> Login(
        LoginUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new LoginUserCommand(
            request.Identifier,
            request.Password,
            Request.Headers["X-Device-Name"].ToString(),
            Request.Headers.UserAgent.ToString(),
            HttpContext.Connection.RemoteIpAddress?.ToString());

        var result = await sender.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return MapErrors<LoginUserResponse>(result.Errors);

        var login = result.Value;

        RefreshTokenCookie.Set(
          Response,
          result.Value.RefreshToken,
          result.Value.RefreshTokenExpiresAtUtc);

        var response = new LoginUserResponse(
            login.UserId,
            login.SessionId,
            login.DisplayName,
            login.Email,
            login.PhoneNumber,
            "Bearer",
            login.AccessToken,
            login.AccessTokenExpiresAtUtc);

        return Ok(response);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(IdentityRateLimitPolicies.Refresh)]
    public async Task<IActionResult> Refresh(
    CancellationToken cancellationToken)
    {
        await antiforgery.ValidateRequestAsync(HttpContext);

        if (!RequestOriginValidator.IsAllowed(Request
            , HttpContext.RequestServices
        .GetRequiredService<IConfiguration>()))
        {
            return Forbid();
        }
        if (!Request.Cookies.TryGetValue(
            RefreshTokenCookie.Name,
            out var refreshToken) ||
            string.IsNullOrWhiteSpace(refreshToken))
        {
            RefreshTokenCookie.Delete(Response);

            return Unauthorized();
        }

        var result = await sender.Send(
            new RefreshTokenCommand(refreshToken),
            cancellationToken);

        if (result.IsFailure)
        {
            RefreshTokenCookie.Delete(Response);

            return Unauthorized();
        }

        RefreshTokenCookie.Set(
            Response,
            result.Value.RefreshToken,
            result.Value.RefreshTokenExpiresAtUtc);

        return Ok(new
        {
            result.Value.UserId,
            result.Value.SessionId,
            TokenType = "Bearer",
            result.Value.AccessToken,
            result.Value.AccessTokenExpiresAtUtc
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(
    CancellationToken cancellationToken)
    {
        await antiforgery.ValidateRequestAsync(HttpContext);

        if (!RequestOriginValidator.IsAllowed(
        Request,
        HttpContext.RequestServices
        .GetRequiredService<IConfiguration>()))
        {
            return Forbid();
        }
        var userIdValue = User.FindFirstValue(
            JwtRegisteredClaimNames.Sub);

        var sessionIdValue = User.FindFirstValue("sid");

        if (!Guid.TryParse(userIdValue, out var userId) ||
            !Guid.TryParse(sessionIdValue, out var sessionId))
        {
            RefreshTokenCookie.Delete(Response);
            return Unauthorized();
        }

        var result = await sender.Send(
            new LogoutUserCommand(userId, sessionId),
            cancellationToken);

        RefreshTokenCookie.Delete(Response);

        if (result.IsFailure)
            return StatusCode(StatusCodes.Status409Conflict);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(
    typeof(GetCurrentUserResponse),
    StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetCurrentUserResponse>> GetCurrentUser(
    CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            JwtRegisteredClaimNames.Sub);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await sender.Send(
            new GetCurrentUserQuery(userId),
            cancellationToken);

        if (result.IsFailure)
            return MapErrors<GetCurrentUserResponse>(result.Errors);

        var user = result.Value;

        var response = new GetCurrentUserResponse(
            user.UserId,
            user.DisplayName,
            user.Email,
            user.PhoneNumber,
            user.AccountStatus,
            user.EmailVerifiedAt,
            user.PhoneVerifiedAt);

        return Ok(response);
    }

    [HttpPut("me")]
    [Authorize]
    [ProducesResponseType(
    typeof(UpdateProfileResponse),
    StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ValidationProblemDetails),
    StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UpdateProfileResponse>> UpdateProfile(
    UpdateProfileRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await sender.Send(
            new UpdateProfileCommand(
                userId,
                request.DisplayName,
                request.Email,
                request.PhoneNumber),
            cancellationToken);

        if (result.IsFailure)
            return MapErrors<UpdateProfileResponse>(result.Errors);

        var profile = result.Value;

        return Ok(new UpdateProfileResponse(
            profile.UserId,
            profile.DisplayName,
            profile.Email,
            profile.PhoneNumber,
            profile.EmailVerifiedAt,
            profile.PhoneVerifiedAt));
    }
    [HttpPut("me/password")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
    typeof(ValidationProblemDetails),
    StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<object>> ChangePassword(
    ChangePasswordRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await sender.Send(
            new ChangePasswordCommand(
                userId,
                request.CurrentPassword,
                request.NewPassword),
            cancellationToken);

        if (result.IsFailure)
            return MapErrors<object>(result.Errors);
        // All sessions were revoked, so clear this browser's refresh cookie.
        RefreshTokenCookie.Delete(Response);

        return NoContent();
    }
    [HttpDelete("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]
    public async Task<ActionResult<object>> DeactivateAccount(
    CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await sender.Send(
            new DeactivateAccountCommand(userId),
            cancellationToken);

        if (result.IsFailure)
            return MapErrors<object>(result.Errors);

        RefreshTokenCookie.Delete(Response);

        return NoContent();
    }
    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult GetCsrfToken()
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);

        return Ok(new
        {
            RequestToken = tokens.RequestToken
        });
    }
    private bool TryGetCurrentUserId(out Guid userId)
    {
        var userIdValue = User.FindFirstValue(
            JwtRegisteredClaimNames.Sub);

        return Guid.TryParse(userIdValue, out userId);
    }
    private ActionResult<TResponse> MapErrors<TResponse>(
        IReadOnlyList<Error> errors)
    {
        if (errors.Count == 0)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "An unexpected error occurred."
                });
        }

        if (errors.All(error =>
            error.Type == ErrorKind.Validation))
        {
            var validationErrors = errors
                .GroupBy(error => error.Code)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(error => error.Description)
                        .ToArray());

            return BadRequest(
                new ValidationProblemDetails(validationErrors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "One or more validation errors occurred."
                });
        }

        var firstError = errors[0];

        var statusCode = firstError.Type switch
        {
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
            ErrorKind.Unexpected => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };

        return StatusCode(
            statusCode,
            new ProblemDetails
            {
                Status = statusCode,
                Title = firstError.Code,
                Detail = string.Join(
                    " ",
                    errors.Select(error => error.Description))
            });
    }
}