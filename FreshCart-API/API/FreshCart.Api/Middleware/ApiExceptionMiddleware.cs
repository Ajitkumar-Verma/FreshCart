using FreshCart.Common.Localization;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Contracts;

namespace FreshCart.Api.Middleware;
public sealed class ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IErrorLocalizer localizer)
    {
        try
        {
            await next(context);
        }
        catch (AppException exception)
        {
            context.Response.StatusCode = exception.StatusCode;
            context.Response.ContentType = "application/json";
            var language = context.Request.Headers["Accept-Language"].FirstOrDefault();
            await context.Response.WriteAsJsonAsync(new ApiResponse<object?>(exception.StatusCode, false, exception.ErrorCode, localizer.GetMessage(exception.ErrorCode, language), null, context.TraceIdentifier, context.Request.Path));
        }
        catch (BadHttpRequestException exception) when (!context.Response.HasStarted)
        {
            var tooLarge = exception.StatusCode == StatusCodes.Status413PayloadTooLarge;
            var code = tooLarge ? AppErrorCodes.PayloadTooLarge : AppErrorCodes.Validation;
            context.Response.StatusCode = exception.StatusCode;
            context.Response.ContentType = "application/json";
            var language = context.Request.Headers["Accept-Language"].FirstOrDefault();
            await context.Response.WriteAsJsonAsync(new ApiResponse<object?>(exception.StatusCode, false, code, localizer.GetMessage(code, language), null, context.TraceIdentifier, context.Request.Path));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled request error. TraceId: {TraceId}", context.TraceIdentifier);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            var language = context.Request.Headers["Accept-Language"].FirstOrDefault();
            await context.Response.WriteAsJsonAsync(new ApiResponse<object?>(StatusCodes.Status500InternalServerError, false, AppErrorCodes.InternalError, localizer.GetMessage(AppErrorCodes.InternalError, language), null, context.TraceIdentifier, context.Request.Path));
        }
    }
}
