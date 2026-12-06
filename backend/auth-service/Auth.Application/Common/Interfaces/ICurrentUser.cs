namespace Auth.Application.Common.Interfaces;

public interface ICurrentUser
{
    Guid? UserId { get; }
    bool HasPermission(string permission);
}
