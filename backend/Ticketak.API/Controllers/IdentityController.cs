using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketak.Application.Identity.Commands.LoginUser;
using Ticketak.Application.Identity.Commands.RegisterUser;
using Ticketak.Contracts.Identity.Login;
using Ticketak.Contracts.Identity.Register;
using Ticketak.Domain.Common.Results;

namespace Ticketak.API.Controllers;

[ApiController]
[Route("api/v1/identity")]
public sealed class IdentityController(
    ISender sender) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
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

        var response = new LoginUserResponse(
            login.UserId,
            login.SessionId,
            login.DisplayName,
            login.Email,
            login.PhoneNumber,
            "Bearer",
            login.AccessToken,
            login.AccessTokenExpiresAtUtc,
            login.RefreshToken,
            login.RefreshTokenExpiresAtUtc);

        return Ok(response);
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