using AutoService.Application.Common;
using AutoService.Domain.Common;
using AutoService.Domain.Entities;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Infrastructure;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var (statusCode, title, detail) = exception switch
        {
            DomainException ex => (StatusCodes.Status400BadRequest, "Нарушено бизнес-правило.", ex.Message),
            NotFoundException ex => (StatusCodes.Status404NotFound, "Ресурс не найден.", ex.Message),
            ConflictException ex => (StatusCodes.Status409Conflict, "Конфликт данных", ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера.", "Произошла непредвиденная ошибка. Повторите попытку позже.")

        };
        switch (exception)
        {
            case NotFoundException:
                logger.LogInformation(
                    "Ресурс не найден: {Message}",
                    exception.Message);
                break;

            case DomainException or ConflictException:
                logger.LogWarning(
                    "Запрос отклонён: {Message}",
                    exception.Message);
                break;

            default:
                logger.LogError(
                    exception,
                    "Необработанное исключение при обработке {Path}",
                    httpContext.Request.Path);
                break;
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;
        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });
    }
}
