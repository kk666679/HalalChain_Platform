using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace HalalChain.Application.Common.Behaviors;

public sealed class AuthorizationBehavior<TRequest, TResponse>(IAuthorizationService authorizationService, IHttpContextAccessor httpContextAccessor)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var authorizeAttribute = typeof(TRequest).GetCustomAttributes(typeof(IAuthorizeData), true).FirstOrDefault() as IAuthorizeData;
        if (authorizeAttribute is null)
            return await next();

        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext?.User.Identity?.IsAuthenticated != true)
            throw new ForbiddenException("Authentication is required to perform this action.");

        var policyName = authorizeAttribute.Policy;
        if (!string.IsNullOrWhiteSpace(policyName))
        {
            var authorizationResult = await authorizationService.AuthorizeAsync(httpContext.User, request, policyName);
            if (!authorizationResult.Succeeded)
                throw new ForbiddenException("You are not authorized to perform this action.");
        }

        var roles = authorizeAttribute.Roles?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (roles is { Length: > 0 } && !roles.Any(httpContext.User.IsInRole))
            throw new ForbiddenException("You are not authorized to perform this action.");

        if (!string.IsNullOrWhiteSpace(authorizeAttribute.AuthenticationSchemes))
        {
            var schemes = authorizeAttribute.AuthenticationSchemes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var schemeAuthenticated = schemes.Any(scheme =>
                string.Equals(httpContext.User.Identity?.AuthenticationType, scheme, StringComparison.OrdinalIgnoreCase));
            if (!schemeAuthenticated)
                throw new ForbiddenException("You are not authorized to perform this action.");
        }

        return await next();
    }
}
