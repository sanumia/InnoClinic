using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Abstractions.Security;

public interface IOfficesClient
{
    Task<bool> OfficeExistsAsync(Guid officeId, CancellationToken ct = default);
}
