using FreshCart.Common.Constants;
using FreshCart.IService.Auditing;
using Microsoft.AspNetCore.Mvc.Controllers;
using System.Security.Claims;
using System.Text.Json;

namespace FreshCart.Api.Middleware;

public sealed class ApiAuditLogMiddleware(RequestDelegate next, ILogger<ApiAuditLogMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IAuditLogService auditLogs)
    {
        await next(context);

        if (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method)
            || context.Response.StatusCode >= StatusCodes.Status400BadRequest)
            return;

        var actorIdValue = context.User.FindFirstValue(TokenClaimNames.Subject);
        if (!Guid.TryParse(actorIdValue, out var actorUserId))
            return;

        var actionDescriptor = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        var entityName = actionDescriptor?.ControllerName ?? "Endpoint";
        var actionName = $"{context.Request.Method} {actionDescriptor?.ActionName ?? context.Request.Path.Value}";
        var entityId = context.Request.RouteValues
            .Where(routeValue => routeValue.Key.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
            .Select(routeValue => Convert.ToString(routeValue.Value))
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
        var details = JsonSerializer.Serialize(new
        {
            context.Response.StatusCode,
            Path = context.Request.Path.Value
        });

        try
        {
            await auditLogs.RecordAsync(actorUserId, actionName, entityName, entityId, details, context.RequestAborted);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not write API audit entry. TraceId: {TraceId}", context.TraceIdentifier);
        }
    }
}
