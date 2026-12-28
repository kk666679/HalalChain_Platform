using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HalalChain.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace HalalChain.Services;

/// <summary>
/// Bridges the application's <see cref="IAuthService"/> JWT state to Blazor's
/// <see cref="AuthenticationStateProvider"/> so that <c>[Authorize]</c> attributes,
/// cascading authentication state and policy checks reflect the real API-issued
/// token instead of fabricated identity data.
/// </summary>
public sealed class PlatformAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private readonly IAuthService _auth;

    public PlatformAuthenticationStateProvider(IAuthService auth)
    {
        _auth = auth;
        _auth.OnAuthStateChanged += HandleAuthStateChanged;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => Task.FromResult(new AuthenticationState(BuildPrincipal(_auth.Token)));

    private void HandleAuthStateChanged()
        => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    private static ClaimsPrincipal BuildPrincipal(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Anonymous();

        try
        {
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token))
                return Anonymous();

            var jwt = handler.ReadJwtToken(token);
            if (jwt.ValidTo < DateTime.UtcNow)
                return Anonymous();

            var identity = new ClaimsIdentity(jwt.Claims, authenticationType: "jwt");
            return new ClaimsPrincipal(identity);
        }
        catch
        {
            return Anonymous();
        }
    }

    private static ClaimsPrincipal Anonymous() => new(new ClaimsIdentity());

    public void Dispose() => _auth.OnAuthStateChanged -= HandleAuthStateChanged;
}