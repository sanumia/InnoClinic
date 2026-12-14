using Profiles.Application.Abstractions.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Infrastructure.Clients;

public class StubAppointmentsClient : IAppointmentsClient
{
    public Task<bool> HasActiveAppointmentsAsync(Guid doctorId, CancellationToken ct = default) =>
        Task.FromResult(false);
}
