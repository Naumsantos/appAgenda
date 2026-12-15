using System.IdentityModel.Tokens.Jwt;
using Agenda.Application.Common;

namespace Agenda.Api.Authentication;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId
    {
        get
        {
            var subject = httpContextAccessor.HttpContext?.User
                .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (Guid.TryParse(subject, out var userId))
            {
                return userId;
            }

            throw new UnauthorizedAccessException("An authenticated user ID is required.");
        }
    }
}
