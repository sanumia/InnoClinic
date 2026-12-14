using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Abstractions.Security;

public interface IServicesClient
{
    Task<bool> SpecializationExistsAsync(string specialization, CancellationToken ct = default);
}
