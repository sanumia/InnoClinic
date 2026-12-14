using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Common.Enums;

public enum ErrorType
{
    Validation = 400,
    Forbidden = 403,
    NotFound = 404,
    Conflict = 409
}
