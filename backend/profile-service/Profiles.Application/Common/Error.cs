using Profiles.Application.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Common;

public record Error(string Code, string Message, ErrorType Type = ErrorType.Validation);
