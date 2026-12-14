using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Abstractions.Security;

public interface IAppointmentsClient
{
    Task<bool> HasActiveAppointmentsAsync(Guid doctorId, CancellationToken ct = default);
}
