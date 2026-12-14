using Profiles.Application.Abstractions.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Infrastructure.Clients;

public class StubOfficesClient : IOfficesClient
{
    public Task<bool> OfficeExistsAsync(Guid officeId, CancellationToken ct = default) =>
        Task.FromResult(officeId != Guid.Empty);
}
