using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.DTOs;

public record StaffWhitelistItemDto(
    Guid Id,
    string Email,
    string RoleName,
    DateTime CreatedAt);
