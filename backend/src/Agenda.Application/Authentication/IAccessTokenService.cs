namespace Agenda.Application.Authentication;

public interface IAccessTokenService
{
    IssuedAccessToken Create(Guid userId);
}
