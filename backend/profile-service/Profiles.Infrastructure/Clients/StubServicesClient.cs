using Profiles.Application.Abstractions.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Infrastructure.Clients;

public class StubServicesClient : IServicesClient
{
    public Task<bool> SpecializationExistsAsync(string specialization, CancellationToken ct = default) =>
        Task.FromResult(!string.IsNullOrWhiteSpace(specialization));
}
