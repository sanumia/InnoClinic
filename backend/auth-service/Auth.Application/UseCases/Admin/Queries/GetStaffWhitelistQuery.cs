using Auth.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.UseCases.Admin.Queries;

public record GetStaffWhitelistQuery : IRequest<IReadOnlyList<StaffWhitelistItemDto>>;
