using HalalChain.Platform.Http.Services;

namespace HalalChain.Services;

public class AuthService : IAuthService
{
    private readonly IPlatformApiClient _api;

    public event Action? OnAuthStateChanged;
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token);
    public string? Token { get; private set; }
    public string? UserName { get; private set; }
    public string? FullName { get; private set; }
    public string? Email { get; private set; }
    public IReadOnlyList<string> Roles { get; private set; } = Array.Empty<string>();
    public IReadOnlyList<string> Permissions { get; private set; } = Array.Empty<string>();

    public AuthService(IPlatformApiClient api) { _api = api; }

    public async Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return new AuthResult(false, Error: "Email and password are required.");

        var result = await _api.LoginAsync(email, password, ct).ConfigureAwait(false);
        if (!result.IsSuccess || result.Data?.Token is null)
            return new AuthResult(false, Error: result.Error ?? "Login failed.");

        Apply(result.Data, email);
        OnAuthStateChanged?.Invoke();
        return new AuthResult(true, Token: Token, UserId: Email);
    }

    public async Task<AuthResult> RegisterAsync(string email, string password, string fullName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || password.Length < 6)
            return new AuthResult(false, Error: "Email and a 6+ char password are required.");

        var result = await _api.RegisterAsync(email, password, fullName, ct).ConfigureAwait(false);
        if (!result.IsSuccess || result.Data?.Token is null)
            return new AuthResult(false, Error: result.Error ?? "Registration failed.");

        Apply(result.Data, email, fullName);
        OnAuthStateChanged?.Invoke();
        return new AuthResult(true, Token: Token, UserId: Email);
    }

    public Task LogoutAsync(CancellationToken ct = default)
    {
        Token = null; UserName = null; FullName = null; Email = null;
        Roles = Array.Empty<string>();
        Permissions = Array.Empty<string>();
        OnAuthStateChanged?.Invoke();
        return Task.CompletedTask;
    }

    public Task<bool> IsAuthenticatedAsync(CancellationToken ct = default)
        => Task.FromResult(IsAuthenticated);

    public Task<string?> GetTokenAsync(CancellationToken ct = default)
        => Task.FromResult(Token);

    private void Apply(HalalChain.Platform.Contracts.Auth.LoginResponse response, string email, string? fullName = null)
    {
        Token = response.Token;
        UserName = response.UserName ?? email;
        FullName = response.FullName ?? fullName ?? email;
        Email = email;
        Roles = response.Roles is { Length: > 0 } ? response.Roles : new[] { "Customer" };
        Permissions = Array.Empty<string>();
    }
}
