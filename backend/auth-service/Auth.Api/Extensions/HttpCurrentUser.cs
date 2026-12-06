using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Auth.Application.Common.Interfaces;

namespace Auth.Api.Extensions;

public class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user?.FindFirstValue(JwtRegisteredClaimNames.Sub);

            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public bool HasPermission(string permission) =>
        _httpContextAccessor.HttpContext?.User.Claims.Any(claim =>
            claim.Type == "permission" && claim.Value == permission) == true;
}
