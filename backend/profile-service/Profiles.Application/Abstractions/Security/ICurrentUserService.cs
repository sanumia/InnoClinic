using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Abstractions.Security;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
