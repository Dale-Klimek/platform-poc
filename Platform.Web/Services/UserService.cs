using System.Security.Claims;
using Platform.Domain.Interfaces;

namespace Platform.Web.Services;

internal sealed record EntraAppIdentifier(string? EntraId, string? AppId, string? DisplayName)
{
    private const string NotAuthenticate = "App not authenticated";

    public string BuildUsername()
    {
        return DisplayName ?? AppId ?? EntraId ?? NotAuthenticate;
    }
}

public interface IEntraUser
{
    string? EntraId { get; }
    string? UserPrincipalName { get; }
    string? FullName { get; }
}

internal sealed class UserService : IUser
{
    private readonly EntraAppIdentifier _appIdentifier;
    private readonly EntraUserInformation _entraUserInformation;

    public UserService(IHttpContextAccessor httpContextAccessor, EntraAppIdentifier appIdentifier)
    {
        _appIdentifier = appIdentifier ?? throw new ArgumentNullException(nameof(appIdentifier));
        if(httpContextAccessor.HttpContext is null)
            _entraUserInformation = new EntraUserInformation(httpContextAccessor.HttpContext?.User);
        UserName = _entraUserInformation is not null ? _entraUserInformation.BuildUsername() : _appIdentifier.BuildUsername();
    }
    public string UserName { get; }
    public EntraAppIdentifier AppIdentifier => _appIdentifier;
    public IEntraUser EntraUser => _entraUserInformation ?? throw new InvalidOperationException("The user does not exist in this context, maybe use the app identifier");
}

internal sealed class EntraUserInformation : IEntraUser
{
    private const string NotAuthenticated = "User not authenticated";
    private readonly ClaimsPrincipal _claimsPrincipal;

    public EntraUserInformation(ClaimsPrincipal? claimsPrincipal)
    {
        _claimsPrincipal = claimsPrincipal ?? throw new ArgumentNullException(nameof(claimsPrincipal));
    }

    public string? UserPrincipalName => _claimsPrincipal.Identity?.Name;

    public string? EntraId => _claimsPrincipal?.FindFirstValue("https://schemas.microsoft.com/identity/claims/objectidentifier");
    public string? FullName => _claimsPrincipal?.FindFirstValue("name");
    public string BuildUsername()
    {
        return UserPrincipalName ?? EntraId ?? FullName ?? NotAuthenticated;
    }
}